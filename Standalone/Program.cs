using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Numerics;
using Raylib_cs;

namespace NGLIOrganogram
{
    class Program
    {
        static void Main(string[] args)
        {
            // Window setup - Resizable and Windows-compliant
            const int screenWidth = 1600;
            const int screenHeight = 900;
            
            Raylib.SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.VSyncHint | ConfigFlags.Msaa4xHint);
            Raylib.InitWindow(screenWidth, screenHeight, "NGLI 3D Organogram");
            Raylib.SetWindowMinSize(800, 600);
            Raylib.SetTargetFPS(60);
            
            // 3D Camera setup
            Camera3D camera = new Camera3D();
            camera.Position = new Vector3(0.0f, 40.0f, 60.0f);
            camera.Target = new Vector3(0.0f, 10.0f, 0.0f);
            camera.Up = new Vector3(0.0f, 1.0f, 0.0f);
            camera.FovY = 45.0f;
            camera.Projection = CameraProjection.Perspective;
            
            // Load companies from database
            string dbPath = "../database/ngli_structure.db";
            List<Company> companies = LoadCompanies(dbPath);
            
            if (companies.Count == 0)
            {
                Console.WriteLine("Failed to load companies. Check database path.");
                return;
            }
            
            // Create bubble positions
            Dictionary<int, BubbleNode> bubbles = CreateBubbleLayout(companies);
            
            // Selected company for info display
            Company selectedCompany = null;
            
            // Main loop
            while (!Raylib.WindowShouldClose())
            {
                // Get current window size (in case user resized)
                int currentWidth = Raylib.GetScreenWidth();
                int currentHeight = Raylib.GetScreenHeight();
                
                // Custom camera controls
                UpdateCustomCamera(ref camera);
                
                // Close info panel with ESC (only if panel is open)
                if (Raylib.IsKeyPressed(KeyboardKey.Escape) && selectedCompany != null)
                {
                    selectedCompany = null;
                }
                
                // Mouse picking
                if (Raylib.IsMouseButtonPressed(MouseButton.Left))
                {
                    bool clickedCloseButton = false;
                    
                    // Check if clicking close button first
                    if (selectedCompany != null)
                    {
                        int panelWidth = 400;
                        int panelX = currentWidth - panelWidth - 20;
                        int panelY = 100;
                        int closeButtonSize = 30;
                        int closeButtonX = panelX + panelWidth - closeButtonSize - 10;
                        int closeButtonY = panelY + 10;
                        
                        if (Raylib.CheckCollisionPointRec(
                            Raylib.GetMousePosition(),
                            new Rectangle(closeButtonX, closeButtonY, closeButtonSize, closeButtonSize)))
                        {
                            selectedCompany = null;
                            clickedCloseButton = true;
                        }
                    }
                    
                    // Check for bubble selection (always, even if panel is open)
                    if (!clickedCloseButton)
                    {
                        Ray ray = Raylib.GetMouseRay(Raylib.GetMousePosition(), camera);
                        
                        foreach (var kvp in bubbles)
                        {
                            BubbleNode bubble = kvp.Value;
                            
                            RayCollision collision = Raylib.GetRayCollisionSphere(ray, bubble.Position, bubble.Radius);
                            if (collision.Hit)
                            {
                                selectedCompany = bubble.Company;
                                break;
                            }
                        }
                    }
                }
                
                Raylib.BeginDrawing();
                Raylib.ClearBackground(new Color(20, 20, 30, 255)); // Dark background
                
                Raylib.BeginMode3D(camera);
                
                // Draw connection lines first (so they appear behind bubbles)
                foreach (var kvp in bubbles)
                {
                    BubbleNode bubble = kvp.Value;
                    
                    if (bubble.Company.ParentID != 0 && bubbles.ContainsKey(bubble.Company.ParentID))
                    {
                        Vector3 parentPos = bubbles[bubble.Company.ParentID].Position;
                        Raylib.DrawCylinderEx(bubble.Position, parentPos, 0.15f, 0.15f, 8, new Color(100, 200, 255, 200));
                    }
                }
                
                // Draw bubbles
                foreach (var kvp in bubbles)
                {
                    BubbleNode bubble = kvp.Value;
                    
                    // Draw bubble
                    Color bubbleColor = bubble.Color;
                    if (selectedCompany != null && selectedCompany.ID == bubble.Company.ID)
                    {
                        bubbleColor = Color.White; // Highlight selected
                        Raylib.DrawSphere(bubble.Position, bubble.Radius * 1.2f, new Color(255, 255, 255, 100)); // Glow effect
                    }
                    
                    Raylib.DrawSphere(bubble.Position, bubble.Radius, bubbleColor);
                    Raylib.DrawSphereWires(bubble.Position, bubble.Radius, 12, 12, new Color(255, 255, 255, 150));
                }
                
                Raylib.EndMode3D();
                
                // Draw floating labels (after 3D mode) - LARGER FONT SIZES
                foreach (var kvp in bubbles)
                {
                    BubbleNode bubble = kvp.Value;
                    Vector3 labelPos = new Vector3(bubble.Position.X, bubble.Position.Y + bubble.Radius + 1.5f, bubble.Position.Z);
                    Vector2 screenPos = Raylib.GetWorldToScreen(labelPos, camera);
                    
                    string label = bubble.Company.ShortName;
                    int fontSize = bubble.Company.Type == "Root" ? 22 : (bubble.Company.Type == "Division" ? 16 : 13);
                    int textWidth = Raylib.MeasureText(label, fontSize);
                    
                    // Draw background bubble for text
                    int padding = 8;
                    Raylib.DrawRectangle(
                        (int)(screenPos.X - textWidth / 2 - padding), 
                        (int)(screenPos.Y - fontSize / 2 - padding / 2),
                        (int)(textWidth + padding * 2), 
                        fontSize + padding,
                        new Color(0, 0, 0, 180)
                    );
                    Raylib.DrawRectangleLines(
                        (int)(screenPos.X - textWidth / 2 - padding), 
                        (int)(screenPos.Y - fontSize / 2 - padding / 2),
                        (int)(textWidth + padding * 2), 
                        fontSize + padding,
                        bubble.Color
                    );
                    
                    Raylib.DrawText(label, (int)(screenPos.X - textWidth / 2), (int)(screenPos.Y - fontSize / 2), fontSize, Color.White);
                }
                
                // Draw UI
                DrawUI(selectedCompany);
                
                // Draw controls - LARGER FONT
                Raylib.DrawText("Right Click + Drag: Rotate | Scroll: Zoom | Arrow Keys: Pan | WASD: Move", 10, 10, 16, Color.White);
                Raylib.DrawText("Left Click: Select Bubble | ESC or X: Close Info", 10, 32, 16, Color.White);
                Raylib.DrawFPS(currentWidth - 100, 10);
                
                Raylib.EndDrawing();
            }
            
            Raylib.CloseWindow();
        }
        
        static void UpdateCustomCamera(ref Camera3D camera)
        {
            float moveSpeed = 0.5f;
            float panSpeed = 0.3f;
            float zoomSpeed = 2.0f;
            float rotationSpeed = 0.005f;
            
            Vector3 centerPoint = new Vector3(0, 10, 0);
            Vector3 forward = Vector3.Normalize(camera.Target - camera.Position);
            Vector3 right = Vector3.Normalize(Vector3.Cross(forward, camera.Up));
            
            // Right mouse button drag - Rotate camera around center
            if (Raylib.IsMouseButtonDown(MouseButton.Right) || Raylib.IsMouseButtonDown(MouseButton.Middle))
            {
                Vector2 mouseDelta = Raylib.GetMouseDelta();
                
                if (mouseDelta.X != 0 || mouseDelta.Y != 0)
                {
                    Vector3 offset = camera.Position - centerPoint;
                    float distance = offset.Length();
                    
                    // Horizontal rotation
                    float angleH = -mouseDelta.X * rotationSpeed;
                    float cosH = MathF.Cos(angleH);
                    float sinH = MathF.Sin(angleH);
                    
                    float newX = offset.X * cosH - offset.Z * sinH;
                    float newZ = offset.X * sinH + offset.Z * cosH;
                    offset.X = newX;
                    offset.Z = newZ;
                    
                    // Vertical rotation
                    Vector3 rightAxis = Vector3.Normalize(Vector3.Cross(offset, camera.Up));
                    float angleV = mouseDelta.Y * rotationSpeed;
                    
                    float cosV = MathF.Cos(angleV);
                    float sinV = MathF.Sin(angleV);
                    
                    Vector3 newOffset = offset * cosV + Vector3.Cross(rightAxis, offset) * sinV;
                    
                    // Clamp vertical angle
                    float verticalAngle = MathF.Acos(Vector3.Dot(Vector3.Normalize(newOffset), Vector3.UnitY));
                    if (verticalAngle > 0.1f && verticalAngle < MathF.PI - 0.1f)
                    {
                        offset = newOffset;
                    }
                    
                    camera.Position = centerPoint + Vector3.Normalize(offset) * distance;
                    camera.Target = centerPoint;
                }
            }
            
            // WASD - Move forward/backward and strafe
            if (Raylib.IsKeyDown(KeyboardKey.W)) { camera.Position += forward * moveSpeed; camera.Target += forward * moveSpeed; }
            if (Raylib.IsKeyDown(KeyboardKey.S)) { camera.Position -= forward * moveSpeed; camera.Target -= forward * moveSpeed; }
            if (Raylib.IsKeyDown(KeyboardKey.A)) { camera.Position -= right * moveSpeed; camera.Target -= right * moveSpeed; }
            if (Raylib.IsKeyDown(KeyboardKey.D)) { camera.Position += right * moveSpeed; camera.Target += right * moveSpeed; }
            
            // Arrow Keys - Pan camera
            if (Raylib.IsKeyDown(KeyboardKey.Up)) { camera.Position += camera.Up * panSpeed; camera.Target += camera.Up * panSpeed; }
            if (Raylib.IsKeyDown(KeyboardKey.Down)) { camera.Position -= camera.Up * panSpeed; camera.Target -= camera.Up * panSpeed; }
            if (Raylib.IsKeyDown(KeyboardKey.Left)) { camera.Position -= right * panSpeed; camera.Target -= right * panSpeed; }
            if (Raylib.IsKeyDown(KeyboardKey.Right)) { camera.Position += right * panSpeed; camera.Target += right * panSpeed; }
            
            // Mouse wheel - Zoom
            float wheelMove = Raylib.GetMouseWheelMove();
            if (wheelMove != 0)
            {
                Vector3 toCenter = centerPoint - camera.Position;
                float currentDistance = toCenter.Length();
                float newDistance = MathF.Max(5.0f, currentDistance - wheelMove * zoomSpeed);
                
                camera.Position = centerPoint - Vector3.Normalize(toCenter) * newDistance;
            }
        }
        
        static Dictionary<int, BubbleNode> CreateBubbleLayout(List<Company> companies)
        {
            Dictionary<int, BubbleNode> bubbles = new Dictionary<int, BubbleNode>();
            
            Company root = companies.Find(c => c.Type == "Root");
            if (root != null)
            {
                bubbles[root.ID] = new BubbleNode
                {
                    Company = root,
                    Position = new Vector3(0, 25, 0),
                    Radius = 4.0f,
                    Color = ParseColor(root.ColorHex)
                };
            }
            
            List<Company> divisions = companies.FindAll(c => c.Type == "Division");
            float divisionRadius = 20f;
            
            for (int i = 0; i < divisions.Count; i++)
            {
                float angle = (360f / divisions.Count) * i * (MathF.PI / 180f);
                Vector3 position = new Vector3(
                    MathF.Cos(angle) * divisionRadius,
                    15,
                    MathF.Sin(angle) * divisionRadius
                );
                
                bubbles[divisions[i].ID] = new BubbleNode
                {
                    Company = divisions[i],
                    Position = position,
                    Radius = 2.5f,
                    Color = ParseColor(divisions[i].ColorHex)
                };
            }
            
            List<Company> companyList = companies.FindAll(c => c.Type == "Company");
            float companyOrbitRadius = 12f;
            
            foreach (var division in divisions)
            {
                List<Company> childCompanies = companyList.FindAll(c => c.ParentID == division.ID);
                Vector3 divisionPos = bubbles[division.ID].Position;
                
                for (int i = 0; i < childCompanies.Count; i++)
                {
                    float angle = (360f / childCompanies.Count) * i * (MathF.PI / 180f);
                    Vector3 offset = new Vector3(
                        MathF.Cos(angle) * companyOrbitRadius,
                        -10,
                        MathF.Sin(angle) * companyOrbitRadius
                    );
                    
                    bubbles[childCompanies[i].ID] = new BubbleNode
                    {
                        Company = childCompanies[i],
                        Position = divisionPos + offset,
                        Radius = 1.5f,
                        Color = ParseColor(childCompanies[i].ColorHex)
                    };
                }
            }
            
            return bubbles;
        }
        
        static void DrawUI(Company company)
        {
            if (company == null) return;
            
            int currentWidth = Raylib.GetScreenWidth();
            int currentHeight = Raylib.GetScreenHeight();
            
            int panelWidth = 400;
            int panelHeight = Math.Min(700, currentHeight - 120);
            int panelX = currentWidth - panelWidth - 20;
            int panelY = 100;
            
            // Panel background
            Raylib.DrawRectangle(panelX, panelY, panelWidth, panelHeight, new Color(0, 0, 0, 220));
            Raylib.DrawRectangleLines(panelX, panelY, panelWidth, panelHeight, Color.White);
            
            // Close button
            int closeButtonSize = 30;
            int closeButtonX = panelX + panelWidth - closeButtonSize - 10;
            int closeButtonY = panelY + 10;
            
            bool isHoveringClose = Raylib.CheckCollisionPointRec(
                Raylib.GetMousePosition(),
                new Rectangle(closeButtonX, closeButtonY, closeButtonSize, closeButtonSize)
            );
            
            Color closeButtonColor = isHoveringClose ? Color.Red : new Color(150, 150, 150, 255);
            Raylib.DrawRectangle(closeButtonX, closeButtonY, closeButtonSize, closeButtonSize, closeButtonColor);
            Raylib.DrawText("X", closeButtonX + 9, closeButtonY + 6, 18, Color.White);
            
            int textX = panelX + 20;
            int textY = panelY + 20;
            
            // Company name - LARGER FONT
            Raylib.DrawText(company.Name, textX, textY, 20, Color.White);
            textY += 32;
            
            // Type and category
            string typeInfo = $"{company.Type} | {company.Category}";
            Raylib.DrawText(typeInfo, textX, textY, 16, Color.LightGray);
            textY += 28;
            
            // Separator
            Raylib.DrawLine(textX, textY, textX + panelWidth - 40, textY, Color.Gray);
            textY += 20;
            
            // Description (word wrap) - LARGER FONT
            DrawTextWrapped(company.Description, textX, textY, 15, panelWidth - 40, Color.White);
        }
        
        static void DrawTextWrapped(string text, int x, int y, int fontSize, int maxWidth, Color color)
        {
            string[] words = text.Split(' ');
            string currentLine = "";
            int currentY = y;
            
            foreach (string word in words)
            {
                string testLine = currentLine + word + " ";
                int lineWidth = Raylib.MeasureText(testLine, fontSize);
                
                if (lineWidth > maxWidth && currentLine.Length > 0)
                {
                    Raylib.DrawText(currentLine, x, currentY, fontSize, color);
                    currentY += fontSize + 6;
                    currentLine = word + " ";
                }
                else
                {
                    currentLine = testLine;
                }
            }
            
            if (currentLine.Length > 0)
            {
                Raylib.DrawText(currentLine, x, currentY, fontSize, color);
            }
        }
        
        static List<Company> LoadCompanies(string dbPath)
        {
            List<Company> companies = new List<Company>();
            
            try
            {
                string connectionString = $"Data Source={dbPath};Version=3;";
                using (var connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Companies ORDER BY ID";
                    
                    using (var command = new SQLiteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            companies.Add(new Company
                            {
                                ID = reader.GetInt32(0),
                                Name = reader.GetString(1),
                                ShortName = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                Type = reader.GetString(3),
                                Category = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                ParentID = reader.IsDBNull(5) ? 0 : reader.GetInt32(5),
                                Description = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                ColorHex = reader.IsDBNull(7) ? "#FFFFFF" : reader.GetString(7)
                            });
                        }
                    }
                }
                
                Console.WriteLine($"Loaded {companies.Count} companies");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
            }
            
            return companies;
        }
        
        static Color ParseColor(string hex)
        {
            if (string.IsNullOrEmpty(hex) || hex[0] != '#' || hex.Length != 7)
                return Color.White;
            
            try
            {
                int r = Convert.ToInt32(hex.Substring(1, 2), 16);
                int g = Convert.ToInt32(hex.Substring(3, 2), 16);
                int b = Convert.ToInt32(hex.Substring(5, 2), 16);
                return new Color(r, g, b, 255);
            }
            catch
            {
                return Color.White;
            }
        }
    }
    
    class Company
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Type { get; set; }
        public string Category { get; set; }
        public int ParentID { get; set; }
        public string Description { get; set; }
        public string ColorHex { get; set; }
    }
    
    class BubbleNode
    {
        public Company Company { get; set; }
        public Vector3 Position { get; set; }
        public float Radius { get; set; }
        public Color Color { get; set; }
    }
}
