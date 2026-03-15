using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_Modul_4
{

    internal class DoorMachine
    {
        enum State {Terkunci,Terbuka,Quit};
        //Quitr state hanya utk menghentikan program
        public static void OpenSasemi()
        {
            State state = State.Terkunci;

            String[] DoorCon = { "Terkunci/Locked", "terbuka/OPEN","Quit"};

            while(state != State.Quit)
            {
                Console.Clear();
                Console.WriteLine($"pintu masih {DoorCon[(int)state]}");
                Console.WriteLine("masukan command");

                string command = Console.ReadLine();

                switch (state) { 
                    case State.Terkunci:
                        if (command == "KunciPintu")
                        {
                            state = State.Terkunci;
                        }else if(command == "Bukapintu")
                        {
                            state= State.Terbuka;
                        }else if (command == "Quit")
                        {
                            state = State.Quit;
                        }
                        else
                        {
                            state = State.Terkunci;
                        }
                    break; 
                    case State.Terbuka:
                        if (command == "KunciPintu")
                        {
                            state = State.Terkunci;
                        }
                        else if (command == "Bukapintu")
                        {
                            state = State.Terbuka;
                        }
                        else if (command == "Quit")
                        {
                            state = State.Quit;
                        }
                        else
                        {
                            state = State.Terkunci;
                        }
                        break;
                }
            }
            Console.WriteLine("Quit pintu?");

        }
    }
}
