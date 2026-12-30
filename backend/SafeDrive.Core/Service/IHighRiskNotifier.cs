namespace SafeDrive.Core.Service;

public interface IHighRiskNotifier
{
    Task NotifyHighRiskDriversAsync(IEnumerable<int> driverIds);
}

