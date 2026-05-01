namespace SOAPPRODUCEWEBSERVICE.Calcservice
{
    public class Calcservcieimpl: ICalcService
    {
        public int add(int fno, int sno)
        {
            return fno + sno;
           
        }
        public int sub(int fno, int sno)
        {
             return fno - sno;
            
        }
        public int mul(int fno, int sno)
        {
            return  fno * sno;
           
        }

    }
}
