using System.ServiceProcess;

namespace Business.Services.Netsis.Rest;

public class RestService : IRestService
{
    public void ServiceRestart()
    {
        ServiceController service = new ServiceController("Netsis NetOpenX Rest Service");

        if (service.Status == ServiceControllerStatus.Stopped)
        {
            service.Start();
            service.WaitForStatus(ServiceControllerStatus.Running);
        }
        else
        {
            service.Stop();
            service.WaitForStatus(ServiceControllerStatus.Stopped);

            service.Start();
            service.WaitForStatus(ServiceControllerStatus.Running);
        }
    }

    public void ForceRestart()
    {
        throw new System.NotImplementedException();
    }
}