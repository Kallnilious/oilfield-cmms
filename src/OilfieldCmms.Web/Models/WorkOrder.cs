public class WorkOrder
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string assetName { get; set; }
    public int AssetId { get; set; }
    public required string Description { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? DueDate { get; set; }
    public required string Status { get; set; }
    public int AssignedToUserId { get; set; }
}