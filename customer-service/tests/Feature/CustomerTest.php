<?php

namespace Tests\Feature;

use App\Models\Customer;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Tests\TestCase;

class CustomerTest extends TestCase
{
    use RefreshDatabase;

    /**
     * Test getting all customers.
     */
    public function test_get_all_customers(): void
    {
        // Create test customers
        $customers = Customer::factory()->count(3)->create();

        $response = $this->getJson('/api/customers');

        $response->assertStatus(200)
            ->assertJsonStructure([
                'data' => [
                    '*' => ['id', 'name', 'created_at', 'updated_at']
                ],
                'current_page',
                'per_page',
                'total'
            ])
            ->assertJsonCount(3, 'data');
    }

    /**
     * Test creating a new customer.
     */
    public function test_create_customer(): void
    {
        $customerData = ['name' => 'John Doe'];

        $response = $this->postJson('/api/customers', $customerData);

        $response->assertStatus(201)
            ->assertJson([
                'name' => 'John Doe'
            ]);

        $this->assertDatabaseHas('customers', $customerData);
    }

    /**
     * Test validation when creating a customer.
     */
    public function test_validation_when_creating_customer(): void
    {
        $response = $this->postJson('/api/customers', []);

        $response->assertStatus(422)
            ->assertJsonValidationErrors(['name']);
    }

    /**
     * Test getting a single customer.
     */
    public function test_get_single_customer(): void
    {
        $customer = Customer::factory()->create();

        $response = $this->getJson("/api/customers/{$customer->id}");

        $response->assertStatus(200)
            ->assertJson([
                'id' => $customer->id,
                'name' => $customer->name
            ]);
    }

    /**
     * Test updating a customer.
     */
    public function test_update_customer(): void
    {
        $customer = Customer::factory()->create();
        $updateData = ['name' => 'Updated Name'];

        $response = $this->putJson("/api/customers/{$customer->id}", $updateData);

        $response->assertStatus(200)
            ->assertJson($updateData);

        $this->assertDatabaseHas('customers', [
            'id' => $customer->id,
            'name' => 'Updated Name'
        ]);
    }

    /**
     * Test deleting a customer.
     */
    public function test_delete_customer(): void
    {
        $customer = Customer::factory()->create();

        $response = $this->deleteJson("/api/customers/{$customer->id}");

        $response->assertStatus(204);
        $this->assertDatabaseMissing('customers', ['id' => $customer->id]);
    }

    /**
     * Test getting a non-existent customer.
     */
    public function test_get_non_existent_customer(): void
    {
        $response = $this->getJson('/api/customers/9999');

        $response->assertStatus(404);
    }
}
