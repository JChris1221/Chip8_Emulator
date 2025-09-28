using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chip8_Interpreter
{
    public partial class CPU
    {

        //void Step(ushort amount)
        //{
        //     pc += amount;
        //}

        //00E0
        //Clear screen
        void CLS()
        {
            this.operName = "CLS";
            for (int x = 0; x < frameBuffer.Length; x++)
            {
                frameBuffer[x] = 0x00;
            }

            pc += 2;
        }

        //00EE
        //Return from subroutine
        void RET()
        {
            this.operName = "RET";
            stackPointer--;
            pc = stack[stackPointer];
            pc += 2;
        }

        //1nnn
        //jump to address nnn
        void JP(ushort opcode)
        {
            this.operName = "JP";
            pc = (ushort)(opcode & 0x0FFF);
        }

        //2nnn
        //Call subroutine at address nnn
        void CALL(ushort opcode)
        {
            this.operName = "CALL";
            stack[stackPointer] = (ushort)(pc);
            stackPointer++;
            pc = (ushort)(opcode & 0x0FFF);
        }

        //3xkk
        //Skip next instruction if vx == kk
        void SE(ushort opcode)
        {
            this.operName = "SE";
            byte x = (byte)((opcode >> 8) & 0x0F); //Address of v register
            byte kk = (byte)(opcode & 0x00FF); // value to compare

            if (V[x] == kk){ //compare v[x] to kk
                pc += 4;
                return;
            }
            pc += 2;

        }

        //4xkk
        //Skip next instruction if vx != kk
        void SNE(ushort opcode)
        {
            this.operName = "SNE";
            byte x = (byte)((opcode >> 8) & 0x0F); //Address of v register
            byte kk = (byte)(opcode & 0x00FF); // value to compare

            if (V[x] != kk)
            { //compare v[x] to kk
                pc += 4;
                return;
            }

            pc += 2;
        }

        //5xy0
        //Skip next instruction if vx == vy
        void SEXY(ushort opcode)
        {
            this.operName = "SEXY";
            byte x = (byte)((opcode >> 8) & 0x0F); //Address of v[x] register
            byte y = (byte)((opcode >> 4) & 0x0F); //Address of v[y] register

            if (V[x] == V[y]) {
                pc += 4;
                return;
            }
            pc += 2;
        }

        //6xkk
        //Set vx register to kk
        void LD(ushort opcode)
        {
            this.operName = "LD";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte kk = (byte)(opcode & 0x00FF);

            V[x] = kk;
            pc += 2;
        }

        //7xkk
        //Adds value of kk to vx
        void ADD(ushort opcode)
        {
            this.operName = "ADD";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte kk = (byte)(opcode & 0x00FF);
            V[x] += kk;
            pc += 2;
        }

        //8xy0
        //Stores value of vy to vx
        void LDXY(ushort opcode)
        {
            this.operName = "LDXY";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);

            V[x] = V[y];
            pc += 2;
        }

        //8xy1
        //performs bitwise OR on vx and vy and stores it on vx
        void ORXY(ushort opcode)
        {
            this.operName = "ORXY";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);

            V[x] = (byte)(V[x] | V[y]);
            pc += 2;
        }

        //8xy2
        //performs bitwise AND on vx and vy and stores it on vx
        void ANDXY(ushort opcode)
        {
            this.operName = "ANDXY";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);

            V[x] = (byte)(V[x] & V[y]);
            pc += 2;
        }

        //8xy3
        //performs bitwise XOR on vx and vy and stores it on vx
        void XORXY(ushort opcode)
        {
            this.operName = "XORXY";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);

            V[x] = (byte)(V[x] ^ V[y]);
            pc += 2;
        }
        //8xy4
        //adds vx and vy and stores carry on vf if answer is greater than 8 bits
        void ADDCarry(ushort opcode)
        {
            this.operName = "ADDCarry";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);

            uint ans = (uint)V[x] + V[y];
            if (ans > 255)
                V[0xF] = 1;
            else
                V[0xF] = 0;

            V[x] = (byte)(ans & 0x00FF);
            pc += 2;
        }
        //8xy5
        //Subtracts vx and vy vf is set to 0 if there is a borrow
        void SUBCarry(ushort opcode)
        {
            this.operName = "SUBCarry";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);

            if (V[x] >= V[y])
                V[0xF] = 0x01;
            else
                V[0xF] = 0x00;

            V[x] = (byte)(V[x] - V[y]);
            pc += 2;
        }

        //8xy6
        //if most siginificant bit of vx is 1 then set vf to 1 else 0 then vx>>1
        void SHR(ushort opcode)
        {
            this.operName = "SHR";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);

            V[0xF] = (byte)((V[x] & 0x01));
            V[x] = (byte)(V[x] >> 1);
            pc += 2;
        }

        //8xy7
        //Subtracts vy and vx vf is set to 0 if there is a borrow
        void SUBN(ushort opcode)
        {
            this.operName = "SUBN";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);

            if (V[y] > V[x])
                V[0xF] = 0x01;
            else
                V[0xF] = 0x00;

            V[x] = (byte)(V[y] - V[x]);
            pc += 2;
        }

        //8xyE
        //if least siginificant bit of vx is 1 then set vf to 1 else 0 then vx<<1
        void SHL(ushort opcode)
        {
            this.operName = "SHL";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);

            V[0xF] = (byte)((V[x] & 0x80) >> 7);
            V[x] = (byte)(V[x] << 1);
            pc += 2;
        }
        //9xy0
        //Skip next instruction if vx != vy
        void SNEXY(ushort opcode)
        {
            this.operName = "SNEXY";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);

            if (V[x] != V[y]){
                pc += 4;
                return;
            }
            pc += 2;
        }

        //Annn
        //Value of I register is set to nnn
        void LDI(ushort opcode)
        {
            this.operName = "LDI";
            i = (ushort)(opcode & 0x0FFF);
            pc += 2;
        }

        //Bnnn
        //Jump to location nnn + 0
        void JPV(ushort opcode)
        {
            this.operName = "JPV";
            pc = (ushort)(opcode + V[0]);
        }
        //Cxkk
        //set vx to (a_random_byte & kk);
        void RND(ushort opcode)
        {
            this.operName = "RND";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte kk = (byte)(opcode & 0x00FF);
            Random r = new Random();
            byte rand = (byte)(r.Next(255));

            V[x] = (byte)(rand & kk);
            pc += 2;
        }
        //Dxyn
        //display n-byte sprite at memory location I at (vx, vy), set vf = collision
        void DRW(ushort opcode)
        {
            this.operName = "DRW";
            byte x = (byte)((opcode >> 8) & 0x0F);
            byte y = (byte)((opcode >> 4) & 0x0F);
            byte n = (byte)(opcode & 0x000F);

            V[0xF] = 0;
            for (int _y = 0; _y < n; _y++)
            {
                byte sprite = (byte)memory[this.i + _y];
                for (int _x = 0; _x < 8; _x++)
                {
                    byte flag = (byte)((sprite >> (7 - _x)) & 0x01); //Get value of bit at 7-_xth place of sprite
                    int index = ((V[x] + _x)%64) + (((V[y] + _y)%32) * 64);//the modulo is used to wrap sprites around the screen
                    byte xor = (byte)(frameBuffer[index] ^ flag);
                    if (frameBuffer[index] == 0x01 && flag == 0x01)
                        V[0xF] = 0x1;

                    frameBuffer[index] = xor;
                }
            }
            pc += 2;
        }

        //Ex9E
        //Skip next instruction if key with value of Vx is pressed
        void SKP(ushort opcode)
        {
            this.operName = "SKP";
            byte x = (byte)((opcode >> 8) & 0x0F);
            if (keys[V[x]] > 0x0) {
                pc += 4;
                return;
            }
            pc += 2;
        }

        //ExA1
        //Skip Next instruction if if key with value of Vx is not pressed
        void SKNP(ushort opcode)
        {
            this.operName = "SKNP";
            byte x = (byte)((opcode >> 8) & 0x0F);
            if (keys[V[x]] == 0x0)
            {
                pc += 4;
                return;
            }
            pc += 2;
        }

        //Fx07
        //Set vx to delay timer value
        void LDXT(ushort opcode)
        {
            this.operName = "LDXT";
            byte x = (byte)((opcode >> 8) & 0x0F);
            V[x] = delayT;
            pc += 2;
        }

        //Fx0A
        //All execution stops until a key is pressed, then the value of that key is stored in Vx.
        void LDXK(ushort opcode) {
            this.operName = "LDXK";
            
            byte x = (byte)((opcode >> 8) & 0x0F);
            for (int j = 0; j < keys.Length; j++)
            {
                if (keys[j] > 0x0)
                {
                    
                    V[x] = (byte)j;
                    pc += 2;
                    return;
                }
            }
        }

        //Fx15
        //Set delay timer to value of Vx
        void LDXTI(ushort opcode)
        {
            this.operName = "LDXTI";
            byte x = (byte)((opcode >> 8) & 0x0F);
            delayT = V[x];
            pc += 2;
        }

        //Fx18
        //Set sound timer to Vx
        void LDST(ushort opcode)
        {
            this.operName = "LDST";
            byte x = (byte)((opcode >> 8) & 0x0F);
            soundT = V[x];
            pc += 2;
        }

        //Fx1E
        //Set I = I + Vx
        void ADDI(ushort opcode)
        {
            this.operName = "ADDI";
            byte x = (byte)((opcode >> 8) & 0x0F);

            i += (ushort)(V[x]);
            
            pc += 2;
        }

        //Fx29
        //Set I = location of sprite to corresponding value of Vx
        void LDF(ushort opcode)
        {
            this.operName = "LDF";
            byte x = (byte)((opcode >> 8) & 0x0F);
            i = (ushort)(V[x] * 5);
            pc += 2;
        }

        //Fx33
        //Store BCD representation of Vx in I, I+1, I+2
        void LDB(ushort opcode)
        {
            this.operName = "LDB";
            byte x = (byte)((opcode >> 8) & 0x0F);
            int dec = (int)V[x];
            memory[i] = (byte)(dec/100); // hundredths
            memory[i + 1] = (byte)((dec%100)/10);//tenths
            memory[i + 2] = (byte)((dec%10));//ones
            pc += 2;
        }

        //Fx55
        //Stores registers V0 through Vx in memory starting at Location I
        void LDIX(ushort opcode)
        {
            this.operName = "LDIX";
            byte x = (byte)((opcode >> 8) & 0x0F);
            for (int j = 0; j <= x; j++)
            {
                memory[i + j] = V[j];
            }
            pc += 2;
        }
        //Fx65
        //stores values from memory starting at address I to registers V0 through Vx from 
        void LDXI(ushort opcode)
        {
            this.operName = "LDXI";
            byte x = (byte)((opcode >> 8) & 0x0F);
            for (int j = 0; j <= x; j++)
            {
                V[j] = memory[i + j];
            }
            pc += 2;
        }
        //Invalid opcode
        void XXX()
        {
            pc += 2;
        }
        void InitializeFonts()
        {
            //0
            memory[0] = 0xF0;
            memory[1] = 0x90;
            memory[2] = 0x90;
            memory[3] = 0x90;
            memory[4] = 0xF0;
            //1
            memory[5] = 0x20;
            memory[6] = 0x60;
            memory[7] = 0x20;
            memory[8] = 0x20;
            memory[9] = 0x70;
            //2
            memory[10] = 0xF0;
            memory[11] = 0x10;
            memory[12] = 0xF0;
            memory[13] = 0x80;
            memory[14] = 0xF0;
            //3
            memory[15] = 0xF0;
            memory[16] = 0x10;
            memory[17] = 0xF0;
            memory[18] = 0x10;
            memory[19] = 0xF0;
            //4
            memory[20] = 0x90;
            memory[21] = 0x90;
            memory[22] = 0xF0;
            memory[23] = 0x10;
            memory[24] = 0x10;
            //5
            memory[25] = 0xF0;
            memory[26] = 0x80;
            memory[27] = 0xF0;
            memory[28] = 0x10;
            memory[29] = 0xF0;
            //6
            memory[30] = 0xF0;
            memory[31] = 0x80;
            memory[32] = 0xF0;
            memory[33] = 0x90;
            memory[34] = 0xF0;
            //7
            memory[35] = 0xF0;
            memory[36] = 0x10;
            memory[37] = 0x20;
            memory[38] = 0x40;
            memory[39] = 0x40;
            //8
            memory[40] = 0xF0;
            memory[41] = 0x90;
            memory[42] = 0xF0;
            memory[43] = 0x90;
            memory[44] = 0xF0;
            //9
            memory[45] = 0xF0;
            memory[46] = 0x90;
            memory[47] = 0xF0;
            memory[48] = 0x10;
            memory[49] = 0xF0;
            //A
            memory[50] = 0xF0;
            memory[51] = 0x90;
            memory[52] = 0xF0;
            memory[53] = 0x90;
            memory[54] = 0x90;
            //B
            memory[55] = 0xE0;
            memory[56] = 0x90;
            memory[57] = 0xE0;
            memory[58] = 0x90;
            memory[59] = 0xE0;
            //C
            memory[60] = 0xF0;
            memory[61] = 0x80;
            memory[62] = 0x80;
            memory[63] = 0x80;
            memory[64] = 0xF0;
            //D
            memory[65] = 0xE0;
            memory[66] = 0x90;
            memory[67] = 0x90;
            memory[68] = 0x90;
            memory[69] = 0xE0;
            //E
            memory[70] = 0xF0;
            memory[71] = 0x80;
            memory[72] = 0xF0;
            memory[73] = 0x80;
            memory[74] = 0xF0;
            //F
            memory[75] = 0xF0;
            memory[76] = 0x80;
            memory[77] = 0xF0;
            memory[78] = 0x80;
            memory[79] = 0x80;
        }
    }
}
