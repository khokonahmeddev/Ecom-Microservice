package micro.ecom.inventory

import com.fasterxml.jackson.databind.ObjectMapper
import org.slf4j.LoggerFactory
import org.springframework.amqp.rabbit.annotation.RabbitListener
import org.springframework.stereotype.Service

@Service
class RabbitMqConsumer(
    private val inventoryRepository: InventoryRepository,
    // Inject Spring's pre-configured ObjectMapper (with Kotlin module registered)
    private val objectMapper: ObjectMapper
) {

    private val logger = LoggerFactory.getLogger(RabbitMqConsumer::class.java)

    @RabbitListener(queues = [RabbitMqConfig.QUEUE_NAME])
    fun handleOrderCreatedMessage(message: String) {
        try {
            logger.info("Received order created message: '$message'")

            // Parse the JSON message into an Order object
            val order = objectMapper.readValue(message, OrderMessage::class.java)
            logger.info("Parsed order: id=${order.id}, productId=${order.productId}, quantityImpact=1")

            // Find the inventory item by productId
            val inventoryItem = inventoryRepository.findByProductId(order.productId.toLong())

            if (inventoryItem != null) {
                // Decrement inventory by 1 (one unit purchased), clamp at 0
                val newQuantity = (inventoryItem.quantity - 1).coerceAtLeast(0)
                inventoryItem.quantity = newQuantity
                inventoryRepository.save(inventoryItem)

                logger.info("Updated inventory for productId=${order.productId}: new quantity=$newQuantity")
                println("✓ Inventory updated: ProductId=${order.productId}, New Quantity=$newQuantity")
            } else {
                logger.warn("Product with id=${order.productId} not found in inventory")
                println("⚠ Product not found in inventory: ProductId=${order.productId}")
            }
        } catch (e: Exception) {
            logger.error("Error processing order message: ${e.message}", e)
            println("✗ Error processing order message: ${e.message}")
        }
    }
}

// Data class to represent the order message structure
data class OrderMessage(
    val id: Int,
    val invoiceNumber: String,
    val grandTotal: Double,
    val productId: Int,
    val customerId: Int,
    val orderStatus: Boolean
)
