using TP_Modul_4;

namespace TP_Modul_4
{
    class Program
    {
        static void Main(string[] args)
        {
            KodePos.Kelurahan search = KodePos.Kelurahan.Batununggal;
            String kodePos = KodePos.GetKodePos(search);

            Console.WriteLine(kodePos);

            DoorMachine.OpenSasemi();
        }
    }
  
}
