using Shared.Enums.Inventory;

namespace Shared.DTOs.Inventory
{
    public class PurchaseProductDto
    {
        public EDocumentType DocumentType => EDocumentType.Purchase;
        public string? ItemNo { get; set; }
        public string? DocumentNo { get; set; }
        public string? ExternalDocumentNo { get; set; }
        public int Quantity { get; set; }

        public void SetItemNo(string itemNo)
        {
            ItemNo = itemNo;
        }
    }
}
