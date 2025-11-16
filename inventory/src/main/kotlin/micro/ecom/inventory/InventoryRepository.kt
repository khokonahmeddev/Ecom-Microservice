package micro.ecom.inventory

import org.springframework.data.jpa.repository.JpaRepository
import org.springframework.stereotype.Repository
import micro.ecom.inventory.InventoryItem

@Repository
interface InventoryRepository : JpaRepository<InventoryItem, Long> {
    fun findByProductId(productId: Long): InventoryItem?
}