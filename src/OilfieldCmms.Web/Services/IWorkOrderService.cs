public interface IWorkOrderService
{
    // A generic Task whose result is a generic List of WorkOrder objects.
    Task<List<WorkOrder>> GetWorkOrdersAsync();
}