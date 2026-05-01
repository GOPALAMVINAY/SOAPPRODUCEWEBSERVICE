using System.ServiceModel;

namespace SOAPPRODUCEWEBSERVICE.Calcservice
{
    [ServiceContract]
    public interface ICalcService
    {
        [OperationContract]
       int add(int fno, int sno);
        [OperationContract]
       int sub(int fno, int sno);
        [OperationContract]
        int  mul(int fno, int sno);
    }
}
