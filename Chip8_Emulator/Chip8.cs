using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Chip8_Interpreter
{
    //struct for storing cpu info
    public struct CPUInfo
    {
        public byte[] VRegisters;
        public ushort ProgramCounter;
        public ushort OpCode;
        public ushort IndexRegister;
        public string OpName;
        public byte StackPointer;
        public byte DelayTimer;
        public byte SoundTimer;
    }
    public partial class CPU
    {
        byte[] V = new byte[16]; //V registers
        public byte[] memory = new byte[4096]; //4kb of memory
        ushort[] stack = new ushort[16]; //48 bytes 16 levels of nesting
        byte stackPointer = 0x0000;
        byte delayT = 0x00; //delay timer
        byte soundT = 0x00; //sound timer
        ushort pc = 0x0200; //program counter
        ushort i = 0x0000; //address|index register
        byte[] frameBuffer = new byte[64 * 32];
        byte[] keys = new byte[16]; //Hex keyboard
        //bool waiting = false;
        Disassembler ds;

        //Debugging
        private ushort CurrentOperation { set; get; }
        private string operName;
        public bool logText; //Activates log Mode

        public byte SoundTimer{get { return this.soundT;}}

        public CPU()
        {  
            ds = new Disassembler(this);
            //Intialize font data
            InitializeFonts();
            this.logText = false;
        }

        public CPUInfo GetDebugInfo()
        {
            CPUInfo info;
            info.VRegisters = this.V;
            info.ProgramCounter = this.pc;
            info.OpCode = this.CurrentOperation;
            info.IndexRegister = this.i;
            info.OpName = this.operName;
            info.StackPointer = this.stackPointer;
            info.DelayTimer = this.delayT;
            info.SoundTimer = this.soundT;
            return info;
        }

        public byte[] GetBuffer()
        {
            return this.frameBuffer;
        }

        public bool LoadRom(string path)
        {
            if (!ds.LoadToMemory(path))
                return false;

            return true;
        }

        //Testing if rom loading is working
        public void PrintRomOpCodes(short startAddress, short endAddress)
        {
            for (int x = startAddress; x < endAddress; x+=2)
            {
                Console.WriteLine(this.memory[x].ToString("X2") +" "+ this.memory[x+1].ToString("X2"));
            }
        }
        
        
        public void Clock()
        {
            ushort operation = (ushort)((this.memory[pc]<<8) | (this.memory[pc+1]));
            this.CurrentOperation = operation;
            ExecuteOpCode(operation);
            
        }

        public void DecrementTimers()
        {
            if (delayT > 0)
                delayT--;
            if (soundT > 0)
                soundT--;
        }

        void ExecuteOpCode(ushort opcode)
        {
            
            byte nib = (byte)((opcode >> 12)&0xF);
            switch (nib)
            {
                case 0x0:
                    byte msb = (byte)(opcode & 0x00FF);
                    if (msb == 0xE0)
                        CLS();
                    else if (msb == 0xEE)
                        RET();
                    else
                        XXX();
                    break;
                case 0x1:
                    JP(opcode);
                    break;
                case 0x2:
                    CALL(opcode);
                    break;
                case 0x3:
                    SE(opcode);
                    break;
                case 0x4:
                    SNE(opcode);
                    break;
                case 0x5:
                    if((opcode & 0x0001) == 0x0)
                        SEXY(opcode);
                    break;
                case 0x6:
                    LD(opcode);
                    break;
                case 0x7:
                    ADD(opcode);
                    break;
                case 0x8:
                    if ((opcode & 0x000F) == 0x0)
                        LDXY(opcode);
                    else if ((opcode & 0x000F) == 0x1)
                        ORXY(opcode);
                    else if ((opcode & 0x000F) == 0x2)
                        ANDXY(opcode);
                    else if ((opcode & 0x000F) == 0x3)
                        XORXY(opcode);
                    else if ((opcode & 0x000F) == 0x4)
                        ADDCarry(opcode);
                    else if ((opcode & 0x000F) == 0x5)
                        SUBCarry(opcode);
                    else if ((opcode & 0x000F) == 0x6)
                        SHR(opcode);
                    else if ((opcode & 0x000F) == 0x7)
                        SUBN(opcode);
                    else if ((opcode & 0x000F) == 0xE)
                        SHL(opcode);
                    else
                        throw new Exception("Invalid opcode");
                    break;
                case 0x9:
                    SNEXY(opcode);
                    break;
                case 0xA:
                    LDI(opcode);
                    break;
                case 0xB:
                    JPV(opcode);
                    break;
                case 0xC:
                    RND(opcode);
                    break;
                case 0xD:
                    DRW(opcode);
                    break;
                case 0xE:
                    if ((opcode & 0x00FF) == 0x9E)
                        SKP(opcode);
                    else if ((opcode & 0x00FF) == 0xA1)
                        SKNP(opcode);
                    else
                        throw new Exception("Invalid opcode");
                    break;
                case 0xF:
                    if ((opcode & 0x00FF) == 0x07)
                        LDXT(opcode);
                    else if ((opcode & 0x00FF) == 0x0A)
                        LDXK(opcode);
                    else if ((opcode & 0x00FF) == 0x15)
                        LDXTI(opcode);
                    else if ((opcode & 0x00FF) == 0x18)
                        LDST(opcode);
                    else if ((opcode & 0x00FF) == 0x1E)
                        ADDI(opcode);
                    else if ((opcode & 0x00FF) == 0x29)
                        LDF(opcode);
                    else if ((opcode & 0x00FF) == 0x33)
                        LDB(opcode);
                    else if ((opcode & 0x00FF) == 0x55)
                        LDIX(opcode);
                    else if ((opcode & 0x00FF) == 0x65)
                        LDXI(opcode);
                    else
                        throw new Exception("Invalid opcode");
                    break;
                default:
                    throw new Exception("Invalid opcode");

            }
            if(logText)
                LogOperation(opcode);
            //if(!waiting)
            //    pc+=2;
        }

        public void LogOperation(ushort opcode)
        {
            string[] log = 
            {
                 "current operation: "+opcode.ToString("X4")+" ("+this.operName+")"
                 //"V0: "+this.V[0x0].ToString("X4"),
                 //"V1: "+this.V[0x1].ToString("X4"),
                 //"V2: "+this.V[0x2].ToString("X4"),
                 //"V3: "+this.V[0x3].ToString("X4"),
                 //"V4: "+this.V[0x4].ToString("X4"),
                 //"V5: "+this.V[0x5].ToString("X4"),
                 //"V6: "+this.V[0x6].ToString("X4"),
                 //"V7: "+this.V[0x7].ToString("X4"),
                 //"V8: "+this.V[0x8].ToString("X4"),
                 //"V9: "+this.V[0x9].ToString("X4"),
                 //"VA: "+this.V[0xA].ToString("X4"),
                 //"VB: "+this.V[0xB].ToString("X4"),
                 //"VC: "+this.V[0xC].ToString("X4"),
                 //"VD: "+this.V[0xD].ToString("X4"),
                 //"VE: "+this.V[0xE].ToString("X4"),
                 //"VF: "+this.V[0xF].ToString("X4")
            };

            System.IO.File.AppendAllLines("Log.txt", log);
        }

        public void ToggleKey(byte val, int index)
        {
            this.keys[index] = val;
        }

        //Clears memory of cpu
        public void Reset()
        {
            Array.Clear(V, 0, V.Length); //V registers
            Array.Clear(memory, 0, memory.Length);
            Array.Clear(stack, 0, stack.Length); //Stack
            stackPointer = 0x0000;
            delayT = 0x00; //delay timer
            soundT = 0x00; //sound timer
            pc = 0x0200; //program counter
            i = 0x0000; //address|index register
            Array.Clear(frameBuffer, 0, frameBuffer.Length);
            this.CurrentOperation = 0;
            this.operName = "";
            Array.Clear(keys, 0, keys.Length);
        }
    }
}