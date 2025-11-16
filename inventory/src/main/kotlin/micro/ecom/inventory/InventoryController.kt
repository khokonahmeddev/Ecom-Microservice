package micro.ecom.inventory
import org.springframework.web.bind.annotation.GetMapping
import org.springframework.web.bind.annotation.RequestMapping
import org.springframework.web.bind.annotation.RestController
import org.springframework.web.bind.annotation.PathVariable
import org.springframework.web.bind.annotation.PostMapping
import org.springframework.web.bind.annotation.RequestBody
import org.springframework.web.bind.annotation.PutMapping
import org.springframework.web.bind.annotation.RequestParam
import org.springframework.web.bind.annotation.DeleteMapping


@RestController
@RequestMapping("/inventory")
class InventoryController(private val inventoryRepository: InventoryRepository
) {

    @GetMapping("/items")
    fun getAllInventoryItems() = inventoryRepository.findAll()

    @GetMapping("/items/{productId}")
    fun getInventoryItemByProductId(@PathVariable productId: Long) =
        inventoryRepository.findByProductId(productId)
            ?: throw RuntimeException("Inventory item not found for productId: $productId")

    @PostMapping("/items")
    fun addInventoryItem(@RequestBody item: InventoryItem): InventoryItem {
        return inventoryRepository.save(item)
    }

    @PutMapping("/items/{id}")
    fun updateInventoryItem(
        @PathVariable id: Long,
        @RequestBody item: InventoryItem
    ): InventoryItem {
        val existing = inventoryRepository.findById(id)
            .orElseThrow { RuntimeException("Inventory item not found for id: $id") }
        existing.quantity = item.quantity
        return inventoryRepository.save(existing)
    }

    @DeleteMapping("/items/{id}")
    fun deleteInventoryItemById(@PathVariable id: Long) {
        if (!inventoryRepository.existsById(id)) {
            throw RuntimeException("Inventory item not found for id: $id")
        }
        inventoryRepository.deleteById(id)
    }
}