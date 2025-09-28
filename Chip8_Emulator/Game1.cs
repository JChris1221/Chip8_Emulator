using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Chip8_Interpreter;
using System;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Media;
using System.IO;

namespace Chip8_Emulator
{
    /// <summary>
    /// This is the main type for your game.
    /// </summary>
    public class Game1 : Game
    {
      
        SpriteFont arial;
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        CPU chip8;
        Texture2D frame;
        SoundEffect beepSound;
        SoundEffectInstance beep;
        bool playing;
        int prevCall;

        //for key inputs
        KeyboardState ks;


        //Rom Selection
        string[] subFolders;
        string[] romNames;
        int folderI;
        int romI;
        const string romRoot = "Chip8_Programs";
        SelectionState selectionState;
        GameState gs;
        public enum SelectionState
        {
            SubFolder, 
            Rom
        }

        public enum GameState
        {
             RomSelecting = 0, Playing = 1
        }

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            graphics.PreferredBackBufferWidth = 600;
            graphics.PreferredBackBufferHeight = 500;
            Content.RootDirectory = "Content";
            Window.Title = "Chip8 Interpreter";
            
        }

        /// <summary>
        /// Allows the game to perform any initialization it needs to before starting to run.
        /// This is where it can query for any required services and load any non-graphic
        /// related content.  Calling base.Initialize will enumerate through any components
        /// and initialize them as well.
        /// </summary>
        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            
            base.Initialize();
        }

        /// <summary>
        /// LoadContent will be called once per game and is the place to load
        /// all of your content.
        /// </summary>
        protected override void LoadContent()
        {
            // Create a new SpriteBatch, which can be used to draw textures.
            spriteBatch = new SpriteBatch(GraphicsDevice);
            // TODO: use this.Content to load your game content here

            //Initialize chip8 cpu
            chip8 = new CPU();
            
            arial = Content.Load<SpriteFont>("Font/Arial");
            //playing = true;

            //Game Variables
            frame = new Texture2D(GraphicsDevice, 64, 32);
            beepSound = Content.Load<SoundEffect>("Sounds/FlatBeep");
            beep = beepSound.CreateInstance();
            beep.IsLooped = true;

            //Rom Selection Variables
            subFolders = Directory.GetDirectories(romRoot);
            folderI = 0;
            romI = 0;
            this.gs = GameState.RomSelecting;
        }

        /// <summary>
        /// UnloadContent will be called once per game and is the place to unload
        /// game-specific content.
        /// </summary>
        protected override void UnloadContent()
        {
            // TODO: Unload any non ContentManager content here
        }

        /// <summary>
        /// Allows the game to run logic such as updating the world,
        /// checking for collisions, gathering input, and playing audio.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here      
            if (gs == GameState.Playing)
                Chip8Update(gameTime);
                    
                
            else if(gs == GameState.RomSelecting)
                SelectRom(gameTime);

            if (Keyboard.GetState().IsKeyDown(Keys.Back) && gs == GameState.Playing)
            {
                chip8 = new CPU();
                gs = GameState.RomSelecting;
                selectionState = SelectionState.Rom;
                prevCall = (int)gameTime.TotalGameTime.TotalMilliseconds;//Prevent double backing
            }
            base.Update(gameTime);
            
        }

        void SelectRom(GameTime gt)
        {
            ks = Keyboard.GetState(); 
            if (gt.TotalGameTime.TotalMilliseconds - prevCall > 100)
            {
                prevCall = (int)gt.TotalGameTime.TotalMilliseconds;

                if (selectionState == SelectionState.SubFolder)
                {
                    if (ks.IsKeyDown(Keys.Enter))
                    {
                        //Load chip8 Programs from subfolder
                        romNames = Directory.GetFiles(subFolders[folderI]);
                        romI = 0;
                        selectionState = SelectionState.Rom;
                    }
                    if (ks.IsKeyDown(Keys.Up))
                        folderI = (folderI<=0)?subFolders.Length-1:folderI-1;
                    if (ks.IsKeyDown(Keys.Down))
                        folderI = (folderI + 1) % subFolders.Length;

                }
                else if (selectionState == SelectionState.Rom)
                {
                    if (ks.IsKeyDown(Keys.Enter))
                    {
                        chip8.LoadRom(romNames[romI]);
                        
                        GenerateFrame(chip8.GetBuffer());
                        gs = GameState.Playing;
                    }
                    if (ks.IsKeyDown(Keys.Back))
                        selectionState = SelectionState.SubFolder;

                    if (ks.IsKeyDown(Keys.Up))
                        romI = (romI <=0) ? romNames.Length - 1 : romI - 1;
                    if (ks.IsKeyDown(Keys.Down))
                        romI = (romI + 1) % romNames.Length;
                    
                }
            }
        }
        void Chip8Update(GameTime gt)
        {
            if (gt.TotalGameTime.TotalMilliseconds - prevCall > 100){
                CheckKeyInputs();
                prevCall = (int)gt.TotalGameTime.TotalMilliseconds;
            }
                 
            for (int x = 0; x < 10; x++)
            {
                chip8.Clock();
                GenerateFrame(chip8.GetBuffer());
            }

            if (chip8.SoundTimer > 0)
            {
                if (beep.State == SoundState.Paused || beep.State == SoundState.Stopped)
                    beep.Play();
            }
            else
            {
                if (beep.State == SoundState.Playing)
                    beep.Pause();
            }


            chip8.DecrementTimers();
        }

        /// <summary>
        /// Check keyboard inputs and map it to keys on cpu
        /// </summary>
        void CheckKeyInputs()
        {
            KeyboardState kbs = Keyboard.GetState();
            
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.X)), 0);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.D1)), 1);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.D2)), 2);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.D3)), 3);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.Q)), 4);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.W)), 5);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.E)), 6);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.A)), 7);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.S)), 8);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.D)), 9);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.Z)), 0xA);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.C)), 0xB);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.D4)), 0xC);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.R)), 0xD);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.F)), 0xE);
            chip8.ToggleKey(System.Convert.ToByte(kbs.IsKeyDown(Keys.V)), 0xF);
        }


        void ResetInputs()
        {
            for (int x = 0; x < 16; x++)
                chip8.ToggleKey(0x0, x);
        }

        /// <summary>
        /// This is called when the game should draw itself.
        /// </summary>
        /// <param name="gameTime">Provides a snapshot of timing values.</param>
        protected override void Draw(GameTime gameTime)
        {
            
            Color c = new Color(97, 78, 120);
            GraphicsDevice.Clear(c);
            if (gs == GameState.Playing)
            {
                DrawFrame();
                DrawCPUInfo();
            }
            else if (gs == GameState.RomSelecting)
                DrawSelectionScreen();
            DrawCPUInfo();

            spriteBatch.Begin();
            spriteBatch.DrawString(arial, "Made by: CrispyCode " + " ", new Vector2(440f, 478f), Color.White);
            spriteBatch.End();
            base.Draw(gameTime);
            
        }

        private void DrawCPUInfo()
        {
            CPUInfo info = this.chip8.GetDebugInfo();
            
            spriteBatch.Begin();
            //OPCode
            spriteBatch.DrawString(arial, "Opcode: " +info.OpCode.ToString("X4")+" ("+info.OpName+")" , new Vector2(10f, 310f), Color.White);

            //V Registers
            string vTextA = "";
            string vTextB = "";
            for (int x = 0; x < info.VRegisters.Length/2; x++)
            {
                vTextA += "V" + x.ToString("X1") +": " + info.VRegisters[x].ToString("X2")+ "\n";
                vTextB += "V" + (x+8).ToString("X1") + ": " + info.VRegisters[x + 8].ToString("X2")+"\n";
            }
            spriteBatch.DrawString(arial, vTextA, new Vector2(12f, 332f), Color.White);
            spriteBatch.DrawString(arial, vTextB, new Vector2(72f, 332f), Color.White);

            //Program Counter
            spriteBatch.DrawString(arial, "Program Counter: "+info.ProgramCounter.ToString("X4"), new Vector2(145f, 332f), Color.White);
            
            //Index Register
            spriteBatch.DrawString(arial, "Index Register: " + info.IndexRegister.ToString("X4"), new Vector2(145f, 352f), Color.White);

            //DelayTimer
            spriteBatch.DrawString(arial, "Delay Timer: " + info.DelayTimer.ToString("X2"), new Vector2(145f, 372f), Color.White);
            
            //SoundTimer
            spriteBatch.DrawString(arial, "Sound Timer: " + info.SoundTimer.ToString("X2"), new Vector2(145f, 392f), Color.White);

            spriteBatch.End();
        }

        //Generates an image based on the cpu buffer
        private void DrawFrame()
        {
            spriteBatch.Begin(SpriteSortMode.Deferred, null, SamplerState.PointClamp, null, null, null, null);
            spriteBatch.Draw(frame, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 9.37f, SpriteEffects.None, 0f);
            spriteBatch.End();
        }

        private void GenerateFrame(byte[] buffer)
        {
            Color a = new Color(67, 48, 90);
            Color b = Color.White;
            Color[] data = new Color[64 * 32];
            for (int x = 0; x < data.Length; x++)
            {
                if (buffer[x] > 0)
                    data[x] = b;
                else
                    data[x] = a;
            }
            frame.SetData(data);
        }

        private void DrawSelectionScreen()
        {
            spriteBatch.Begin();
            spriteBatch.DrawString(arial, "UP & DOWN = navigate\nENTER = confirm\nBACKSPACE = back\nESC = quit", new Vector2(12f, 12f), Color.White);
            if(this.selectionState == SelectionState.SubFolder)
                spriteBatch.DrawString(arial, "Select Folder: \n" + subFolders[folderI], new Vector2(12f, 84f), Color.White);
            else if (this.selectionState == SelectionState.Rom)
                spriteBatch.DrawString(arial, "Select Rom: \n" + romNames[romI], new Vector2(12f, 84f), Color.White);
           
            spriteBatch.End();

        }
    }
}
