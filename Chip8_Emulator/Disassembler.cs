using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
namespace Chip8_Interpreter
{
    //Converts ch8 files and loads to the cpu
    class Disassembler
    {
        FileStream fs;
        CPU ch8;
        public Disassembler(CPU cpu)
        {
            this.ch8 = cpu;
        }
        public ushort opCode { get; set; }
        public ushort GetOpCode()
        {
            byte[] b = new byte[2];
            fs.Read(b, 0, 2);
            opCode = (ushort)((b[0])<<8 | (b[1]));
            return opCode;
        }

        //reads a rom and transfers to memory
        public bool LoadToMemory(string path)
        {
            //try
            //{
                fs = new FileStream(path, FileMode.Open);
                ushort address = 0x200;
                while (fs.Position < fs.Length)
                {
                    this.ch8.memory[address] = (byte)fs.ReadByte();
                    address++;
                }
                fs.Close();
                return true;
            //}
            //catch (FileNotFoundException)
            //{
            //    return false;
            //}
        }
    }
}
