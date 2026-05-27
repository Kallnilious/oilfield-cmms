public class InMemoryWorkOrderService : IWorkOrderService
{
    private readonly List<WorkOrder> _workOrders;

    public InMemoryWorkOrderService()
    {
        _workOrders = new List<WorkOrder>
        {
            new WorkOrder
            {
                Id = 1,
                Title = "Fix leaking valve",
                assetName = "Pump A",
                AssetId = 101,
                Description = "The valve on Pump A is leaking and needs to be repaired.",
                CreatedDate = DateTime.Now.AddDays(-2),
                DueDate = DateTime.Now.AddDays(5),
                Status = "Open",
                AssignedToUserId = 1
            },
            new WorkOrder
            {
                Id = 2,
                Title = "Replace worn-out gasket",
                assetName = "Compressor B",
                AssetId = 102,
                Description = "The gasket on Compressor B is worn out and needs to be replaced.",
                CreatedDate = DateTime.Now.AddDays(-1),
                DueDate = DateTime.Now.AddDays(3),
                Status = "In Progress",
                AssignedToUserId = 2
            }
        };
    }

    public Task<List<WorkOrder>> GetWorkOrdersAsync()
    {
        return Task.FromResult(_workOrders);
    }
}