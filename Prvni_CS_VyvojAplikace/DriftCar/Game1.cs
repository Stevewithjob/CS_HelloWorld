
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace DriftCar
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private BasicEffect _effect;

        // Hráč
        private Vector3 _playerPos;
        private Vector3 _playerVelocity;
        private float _playerRotation;
        private float _targetRotation;
        private bool _isGrounded;

        // Konstanty
        private const float Gravity = -0.02f;
        private const float JumpForce = 0.4f;
        private const float MoveSpeed = 0.15f;

        // Kamera
        private Vector3 _cameraPos;
        private float _cameraRotation;

        // Platformy
        private List<Platform> _platforms;

        // Pro kreslení
        private VertexPositionColor[] _cubeVertices;
        private short[] _cubeIndices;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;

            _graphics.PreferredBackBufferWidth = 1280;
            _graphics.PreferredBackBufferHeight = 720;
        }

        protected override void Initialize()
        {
            _playerPos = new Vector3(0, 3, 0);
            _playerVelocity = Vector3.Zero;
            _playerRotation = 0f;
            _targetRotation = 0f;
            _cameraRotation = 0f;
            _isGrounded = false;

            _platforms = new List<Platform>();
            CreateLevel();

            base.Initialize();
        }

        private void CreateLevel()
        {
            // Podlaha - úroveň 0
            _platforms.Add(new Platform(new Vector3(0, 0, 0), new Vector3(30, 1, 30), Color.Green));

            // === ÚROVEŇ 1 === (výška 2m)
            _platforms.Add(new Platform(new Vector3(3, 2, 0), new Vector3(2.5f, 1, 2.5f), Color.SaddleBrown));

            // === ÚROVEŇ 2 === (výška 4m)
            _platforms.Add(new Platform(new Vector3(6, 4, 0), new Vector3(2.5f, 1, 2.5f), Color.Chocolate));

            // === ÚROVEŇ 3 === (výška 6m)
            _platforms.Add(new Platform(new Vector3(9, 6, -2), new Vector3(2.5f, 1, 2.5f), Color.Peru));

            // === ÚROVEŇ 4 === (výška 8m)
            _platforms.Add(new Platform(new Vector3(9, 8, -5), new Vector3(3, 1, 3), Color.Orange));

            // === ÚROVEŇ 5 === (výška 10m)
            _platforms.Add(new Platform(new Vector3(6, 10, -7), new Vector3(2.5f, 1, 2.5f), Color.OrangeRed));

            // === ÚROVEŇ 6 === (výška 12m)
            _platforms.Add(new Platform(new Vector3(3, 12, -7), new Vector3(2.5f, 1, 2.5f), Color.Red));

            // === ÚROVEŇ 7 === (výška 14m)
            _platforms.Add(new Platform(new Vector3(0, 14, -5), new Vector3(2.5f, 1, 2.5f), Color.Purple));

            // === ÚROVEŇ 8 === (výška 16m)
            _platforms.Add(new Platform(new Vector3(-3, 16, -5), new Vector3(2.5f, 1, 2.5f), Color.MediumPurple));

            // === ÚROVEŇ 9 === (výška 18m)
            _platforms.Add(new Platform(new Vector3(-6, 18, -3), new Vector3(2.5f, 1, 2.5f), Color.BlueViolet));

            // === ÚROVEŇ 10 === (výška 20m)
            _platforms.Add(new Platform(new Vector3(-8, 20, 0), new Vector3(3, 1, 3), Color.Blue));

            // === ÚROVEŇ 11 === (výška 22m)
            _platforms.Add(new Platform(new Vector3(-8, 22, 3), new Vector3(2.5f, 1, 2.5f), Color.CornflowerBlue));

            // === ÚROVEŇ 12 === (výška 24m)
            _platforms.Add(new Platform(new Vector3(-6, 24, 6), new Vector3(2.5f, 1, 2.5f), Color.DodgerBlue));

            // === ÚROVEŇ 13 === (výška 26m)
            _platforms.Add(new Platform(new Vector3(-3, 26, 8), new Vector3(2.5f, 1, 2.5f), Color.Cyan));

            // === ÚROVEŇ 14 === (výška 28m)
            _platforms.Add(new Platform(new Vector3(0, 28, 9), new Vector3(2.5f, 1, 2.5f), Color.Turquoise));

            // === ÚROVEŇ 15 === (výška 30m)
            _platforms.Add(new Platform(new Vector3(3, 30, 9), new Vector3(2.5f, 1, 2.5f), Color.Lime));

            // === ÚROVEŇ 16 === (výška 32m)
            _platforms.Add(new Platform(new Vector3(6, 32, 8), new Vector3(2.5f, 1, 2.5f), Color.LimeGreen));

            // === ÚROVEŇ 17 === (výška 34m)
            _platforms.Add(new Platform(new Vector3(9, 34, 6), new Vector3(2.5f, 1, 2.5f), Color.YellowGreen));

            // === ÚROVEŇ 18 === (výška 36m)
            _platforms.Add(new Platform(new Vector3(11, 36, 3), new Vector3(2.5f, 1, 2.5f), Color.Yellow));

            // === ÚROVEŇ 19 === (výška 38m)
            _platforms.Add(new Platform(new Vector3(11, 38, 0), new Vector3(2, 1, 2), Color.Gold));

            // === ÚROVEŇ 20 - FINÁLE === (výška 40m)
            _platforms.Add(new Platform(new Vector3(11, 40, -3), new Vector3(4, 1, 4), Color.HotPink));
        }

        protected override void LoadContent()
        {
            _effect = new BasicEffect(GraphicsDevice);
            _effect.VertexColorEnabled = true;
            _effect.LightingEnabled = false;

            CreateCubeMesh();
        }

        private void CreateCubeMesh()
        {
            _cubeVertices = new VertexPositionColor[24];

            // Přední strana
            _cubeVertices[0] = new VertexPositionColor(new Vector3(-0.5f, -0.5f, 0.5f), Color.White);
            _cubeVertices[1] = new VertexPositionColor(new Vector3(-0.5f, 0.5f, 0.5f), Color.White);
            _cubeVertices[2] = new VertexPositionColor(new Vector3(0.5f, 0.5f, 0.5f), Color.White);
            _cubeVertices[3] = new VertexPositionColor(new Vector3(0.5f, -0.5f, 0.5f), Color.White);

            // Zadní strana
            _cubeVertices[4] = new VertexPositionColor(new Vector3(-0.5f, -0.5f, -0.5f), Color.White);
            _cubeVertices[5] = new VertexPositionColor(new Vector3(0.5f, -0.5f, -0.5f), Color.White);
            _cubeVertices[6] = new VertexPositionColor(new Vector3(0.5f, 0.5f, -0.5f), Color.White);
            _cubeVertices[7] = new VertexPositionColor(new Vector3(-0.5f, 0.5f, -0.5f), Color.White);

            // Horní strana
            _cubeVertices[8] = new VertexPositionColor(new Vector3(-0.5f, 0.5f, 0.5f), Color.White);
            _cubeVertices[9] = new VertexPositionColor(new Vector3(-0.5f, 0.5f, -0.5f), Color.White);
            _cubeVertices[10] = new VertexPositionColor(new Vector3(0.5f, 0.5f, -0.5f), Color.White);
            _cubeVertices[11] = new VertexPositionColor(new Vector3(0.5f, 0.5f, 0.5f), Color.White);

            // Spodní strana
            _cubeVertices[12] = new VertexPositionColor(new Vector3(-0.5f, -0.5f, 0.5f), Color.White);
            _cubeVertices[13] = new VertexPositionColor(new Vector3(0.5f, -0.5f, 0.5f), Color.White);
            _cubeVertices[14] = new VertexPositionColor(new Vector3(0.5f, -0.5f, -0.5f), Color.White);
            _cubeVertices[15] = new VertexPositionColor(new Vector3(-0.5f, -0.5f, -0.5f), Color.White);

            // Levá strana
            _cubeVertices[16] = new VertexPositionColor(new Vector3(-0.5f, -0.5f, 0.5f), Color.White);
            _cubeVertices[17] = new VertexPositionColor(new Vector3(-0.5f, -0.5f, -0.5f), Color.White);
            _cubeVertices[18] = new VertexPositionColor(new Vector3(-0.5f, 0.5f, -0.5f), Color.White);
            _cubeVertices[19] = new VertexPositionColor(new Vector3(-0.5f, 0.5f, 0.5f), Color.White);

            // Pravá strana
            _cubeVertices[20] = new VertexPositionColor(new Vector3(0.5f, -0.5f, 0.5f), Color.White);
            _cubeVertices[21] = new VertexPositionColor(new Vector3(0.5f, 0.5f, 0.5f), Color.White);
            _cubeVertices[22] = new VertexPositionColor(new Vector3(0.5f, 0.5f, -0.5f), Color.White);
            _cubeVertices[23] = new VertexPositionColor(new Vector3(0.5f, -0.5f, -0.5f), Color.White);

            _cubeIndices = new short[]
            {
                0, 1, 2, 0, 2, 3,       // Přední
                4, 5, 6, 4, 6, 7,       // Zadní
                8, 9, 10, 8, 10, 11,    // Horní
                12, 13, 14, 12, 14, 15, // Spodní
                16, 17, 18, 16, 18, 19, // Levá
                20, 21, 22, 20, 22, 23  // Pravá
            };
        }

        protected override void Update(GameTime gameTime)
        {
            if (Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            KeyboardState kb = Keyboard.GetState();

            // Pohyb relativní ke kameře
            Vector3 move = Vector3.Zero;

            // Transformace pohybu podle směru kamery
            Vector2 forward = new Vector2((float)Math.Sin(_cameraRotation), (float)Math.Cos(_cameraRotation));
            Vector2 right = new Vector2((float)Math.Cos(_cameraRotation), -(float)Math.Sin(_cameraRotation));

            if (kb.IsKeyDown(Keys.W)) move += new Vector3(forward.X, 0, -forward.Y);  // Opačně než S
            if (kb.IsKeyDown(Keys.S)) move += new Vector3(forward.X, 0, forward.Y);
            if (kb.IsKeyDown(Keys.A)) move += new Vector3(-right.X, 0, -right.Y);
            if (kb.IsKeyDown(Keys.D)) move += new Vector3(right.X, 0, right.Y);

            if (move != Vector3.Zero)
            {
                move.Normalize();

                // Cílová rotace směrem pohybu
                _targetRotation = (float)Math.Atan2(move.X, move.Z);

                // Plynulé otáčení
                float rotDiff = _targetRotation - _playerRotation;

                // Normalizace úhlu na -PI až PI
                while (rotDiff > MathHelper.Pi) rotDiff -= MathHelper.TwoPi;
                while (rotDiff < -MathHelper.Pi) rotDiff += MathHelper.TwoPi;

                _playerRotation += rotDiff * 0.15f;

                _playerPos.X += move.X * MoveSpeed;
                _playerPos.Z += move.Z * MoveSpeed;
            }

            // Skákání
            if (kb.IsKeyDown(Keys.Space) && _isGrounded)
            {
                _playerVelocity.Y = JumpForce;
                _isGrounded = false;
            }

            // Gravitace
            _playerVelocity.Y += Gravity;
            _playerPos.Y += _playerVelocity.Y;

            // Kolize s platformami
            _isGrounded = false;
            foreach (var plat in _platforms)
            {
                // Jednoduchá AABB kolize
                float halfW = plat.Size.X / 2 + 0.5f;
                float halfH = plat.Size.Y / 2 + 0.5f;
                float halfD = plat.Size.Z / 2 + 0.5f;

                if (_playerPos.X > plat.Position.X - halfW &&
                    _playerPos.X < plat.Position.X + halfW &&
                    _playerPos.Z > plat.Position.Z - halfD &&
                    _playerPos.Z < plat.Position.Z + halfD)
                {
                    float topY = plat.Position.Y + plat.Size.Y / 2;

                    if (_playerPos.Y < topY + 1 && _playerPos.Y > topY - 1 && _playerVelocity.Y <= 0)
                    {
                        _playerPos.Y = topY + 0.5f;
                        _playerVelocity.Y = 0;
                        _isGrounded = true;
                    }
                }
            }

            // Reset při pádu
            if (_playerPos.Y < -10)
            {
                _playerPos = new Vector3(0, 3, 0);
                _playerVelocity = Vector3.Zero;
            }

            // Kamera plynule sleduje Maria - vždy mu kouká na záda
            float targetCameraRotation = _playerRotation;

            // Plynulý přechod kamery
            float camRotDiff = targetCameraRotation - _cameraRotation;
            while (camRotDiff > MathHelper.Pi) camRotDiff -= MathHelper.TwoPi;
            while (camRotDiff < -MathHelper.Pi) camRotDiff += MathHelper.TwoPi;

            _cameraRotation += camRotDiff * 0.1f;

            // Pozice kamery za zády
            float camDist = 12f;
            float camHeight = 6f;

            Vector3 camOffset = new Vector3(
                (float)Math.Sin(_cameraRotation) * camDist,
                camHeight,
                (float)Math.Cos(_cameraRotation) * camDist
            );

            _cameraPos = _playerPos + camOffset;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // Depth buffer
            GraphicsDevice.DepthStencilState = DepthStencilState.Default;

            // View a Projection
            _effect.View = Matrix.CreateLookAt(_cameraPos, _playerPos, Vector3.Up);
            _effect.Projection = Matrix.CreatePerspectiveFieldOfView(
                MathHelper.ToRadians(45),
                GraphicsDevice.Viewport.AspectRatio,
                0.1f,
                100f
            );

            // Vykresli platformy
            foreach (var plat in _platforms)
            {
                DrawBox(plat.Position, plat.Size, plat.Color);
            }

            // Vykresli hráče (Mario) s rotací
            Matrix marioRotation = Matrix.CreateRotationY(_playerRotation);
            DrawBoxWithRotation(_playerPos, new Vector3(1, 1, 1), Color.Red, marioRotation);
            DrawBoxWithRotation(_playerPos + new Vector3(0, 0.6f, 0), new Vector3(0.8f, 0.3f, 0.8f), Color.DarkRed, marioRotation);

            base.Draw(gameTime);
        }

        private void DrawBox(Vector3 pos, Vector3 scale, Color color)
        {
            _effect.World = Matrix.CreateScale(scale) * Matrix.CreateTranslation(pos);

            // Nastavení barvy všem vertexům
            for (int i = 0; i < _cubeVertices.Length; i++)
            {
                _cubeVertices[i].Color = color;
            }

            foreach (EffectPass pass in _effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                GraphicsDevice.DrawUserIndexedPrimitives(
                    PrimitiveType.TriangleList,
                    _cubeVertices, 0, _cubeVertices.Length,
                    _cubeIndices, 0, _cubeIndices.Length / 3
                );
            }
        }

        private void DrawBoxWithRotation(Vector3 pos, Vector3 scale, Color color, Matrix rotation)
        {
            _effect.World = Matrix.CreateScale(scale) * rotation * Matrix.CreateTranslation(pos);

            // Nastavení barvy všem vertexům
            for (int i = 0; i < _cubeVertices.Length; i++)
            {
                _cubeVertices[i].Color = color;
            }

            foreach (EffectPass pass in _effect.CurrentTechnique.Passes)
            {
                pass.Apply();
                GraphicsDevice.DrawUserIndexedPrimitives(
                    PrimitiveType.TriangleList,
                    _cubeVertices, 0, _cubeVertices.Length,
                    _cubeIndices, 0, _cubeIndices.Length / 3
                );
            }
        }
    }

    public class Platform
    {
        public Vector3 Position { get; set; }
        public Vector3 Size { get; set; }
        public Color Color { get; set; }

        public Platform(Vector3 pos, Vector3 size, Color color)
        {
            Position = pos;
            Size = size;
            Color = color;
        }
    }
}