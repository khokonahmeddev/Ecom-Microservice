<x-mail::message>
# 🎉 Welcome to {{ config('app.name') }}!

Thank you for your order, {{ $order->customer_name }}! We're excited to have you as our valued customer.

## Order Details
**Order Number:** #{{ $order->id }}
**Order Date:** {{ $order->created_at->format('F j, Y') }}
**Total Amount:** ${{ number_format($order->total, 2) }}

### Items Ordered:
@foreach($order->items as $item)
- {{ $item->name }} x{{ $item->quantity }} - ${{ number_format($item->price * $item->quantity, 2) }}
@endforeach

<x-mail::button :url="route('orders.track', ['order' => $order->id])">
Track Your Order
</x-mail::button>

### What's Next?
- You'll receive a shipping confirmation email once your order is on its way
- Expected delivery: {{ now()->addDays(3)->format('F j, Y') }}
- Need help? Contact our support team at support@example.com

Thanks again for shopping with us!

Warm regards,<br>
The {{ config('app.name') }} Team
</x-mail::message>
