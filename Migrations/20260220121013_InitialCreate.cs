using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FitnessHub.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BlogPosts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Excerpt = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Tags = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReadTimeMinutes = table.Column<int>(type: "int", nullable: false),
                    PublishedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogPosts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Subject = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FitnessPrograms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FitnessPrograms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GalleryItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Caption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GalleryItems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MembershipPlans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Duration = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MembershipPlans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GoogleId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Registrations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    MembershipPlanId = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Registrations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Registrations_MembershipPlans_MembershipPlanId",
                        column: x => x.MembershipPlanId,
                        principalTable: "MembershipPlans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Registrations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    RegistrationId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Method = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TransactionRef = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Registrations_RegistrationId",
                        column: x => x.RegistrationId,
                        principalTable: "Registrations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Payments_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "BlogPosts",
                columns: new[] { "Id", "Content", "Excerpt", "ImageUrl", "PublishedAt", "ReadTimeMinutes", "Tags", "Title" },
                values: new object[,]
                {
                    { 1, "Eating right is as important as training right. Here are five evidence-backed tips: (1) Prioritise protein at every meal, aiming for 1.6–2.2 g per kg of bodyweight. (2) Time carbohydrates around workouts for maximum energy. (3) Don't fear dietary fat — omega-3s support recovery. (4) Stay hydrated — even mild dehydration impairs performance. (5) Plan meals ahead to avoid poor food choices when busy.", "Fuel your workouts and recovery with evidence-based nutrition strategies used by athletes.", "/images/blog/nutra_tips.jpeg", new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Utc), 5, "Nutrition,Health,Science", "5 Science-Backed Nutrition Tips" },
                    { 2, "Starting from scratch? Here's how to build a solid foundation: (1) Choose compound movements — squats, deadlifts, press, rows. (2) Train 3 days per week with at least one rest day between sessions. (3) Progress gradually — add 5% load or one extra rep each week. (4) Include a warm-up and cool-down. (5) Track your workouts to stay accountable.", "A practical beginner guide to designing a balanced, effective training programme.", "/images/blog/first_workout_routine.jpeg", new DateTime(2026, 1, 17, 0, 0, 0, 0, DateTimeKind.Utc), 6, "Training,Beginner,Fitness", "Building Your First Workout Routine" },
                    { 3, "Exercise is one of the most powerful tools for mental health. Studies show 30 minutes of moderate activity three times a week reduces depression symptoms as effectively as medication in mild-to-moderate cases. Exercise releases endorphins, improves sleep quality, boosts self-esteem and reduces cortisol levels. Start small — even a 10-minute walk makes a difference.", "How regular physical activity can reduce anxiety, depression and improve cognitive function.", "/images/blog/mind_body.jpeg", new DateTime(2026, 1, 24, 0, 0, 0, 0, DateTimeKind.Utc), 4, "MentalHealth,Wellness,Mindfulness", "Mind & Body: Mental Health and Exercise" },
                    { 4, "Exam stress is real — but the right food can sharpen your focus. Key foods: blueberries (antioxidants protecting brain cells), fatty fish (omega-3 for memory), dark chocolate (flavonoids boosting blood flow), eggs (choline for neurotransmitters), green tea (L-theanine + caffeine for calm focus). Avoid excessive sugar and ultra-processed snacks that cause energy crashes.", "Supercharge your study sessions with these memory-boosting foods and meal ideas.", "/images/blog/brain_food.png", new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, "Nutrition,Students,Brain", "Brain Food for Exam Season" },
                    { 5, "Calisthenics is the art of using bodyweight as resistance. Key movements: push-ups (chest, triceps, shoulders), pull-ups (back, biceps), dips, squats and lunges, pike presses and handstand progressions. The beauty is that you can train anywhere — your room, a park, or a corridor. Focus on form before volume, then progress to harder variations.", "Build real strength and muscle using only your bodyweight — no gym required.", "/images/blog/calisthenic.png", new DateTime(2026, 2, 7, 0, 0, 0, 0, DateTimeKind.Utc), 6, "Calisthenics,Bodyweight,Training", "Calisthenics: Train Anywhere, No Equipment" },
                    { 6, "Eating healthy doesn't have to be expensive. Try these budget-friendly meals: (1) Oats with banana and peanut butter — RM3. (2) Egg and vegetable fried rice — RM5. (3) Tuna pasta with olive oil and garlic — RM6. (4) Lentil soup with bread — RM4. (5) Greek yogurt with granola — RM5. Buying in bulk and meal prepping on Sundays saves both time and money.", "Eating healthy on a student budget is easier than you think. Here are our top picks.", "/images/blog/budget_meal.png", new DateTime(2026, 2, 14, 0, 0, 0, 0, DateTimeKind.Utc), 4, "Nutrition,Budget,Students", "Healthy Meals Under RM15" },
                    { 7, "Humans are social creatures and training in groups leverages that. Research shows exercising with others increases effort by 200% (the Köhler effect). Group classes create accountability, healthy competition and fun. Join a team sport, fitness class or find a training partner to stay consistent.", "Working out with others is scientifically proven to enhance performance and consistency.", "/images/blog/social_fitness.png", new DateTime(2026, 2, 18, 0, 0, 0, 0, DateTimeKind.Utc), 5, "Community,Motivation,Fitness", "Social Fitness: How Group Training Boosts Motivation" }
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "Id", "Date", "Description", "ImageUrl", "Location", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 3, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "De-stress during exam period with a calming yoga session led by our certified instructor.", "/images/events/yoga.jpeg", "APU Campus", "Exam Stress Relief Yoga" },
                    { 2, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Learn how to prepare healthy, balanced meals on a student budget.", "/images/events/nutrition_masterclass.jpeg", "APU Nutrition Lab", "Student Budget Meal Prep" },
                    { 3, new DateTime(2026, 4, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Compete against other faculties in a fun multi-sport challenge.", "/images/events/sports_challenge.png", "APU Sports Hall", "Inter-Faculty Sports Challenge" },
                    { 4, new DateTime(2026, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "A high-energy dance fitness class featuring popular K-Pop choreography.", "/images/events/dance.jpg", "APU Dance Studio", "K-Pop Dance Fitness" },
                    { 5, new DateTime(2026, 4, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "Expert-led workshop covering mindfulness, stress management and sleep hygiene.", "/images/events/mental_health.png", "APU Lecture Hall", "Mental Wellness Workshop" },
                    { 6, new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Annual campus run open to all students and staff. 3 km and 5 km routes.", "/images/events/running.png", "APU Campus Grounds", "APU Campus Run 2026" }
                });

            migrationBuilder.InsertData(
                table: "FitnessPrograms",
                columns: new[] { "Id", "Description", "ImageUrl", "Title" },
                values: new object[,]
                {
                    { 1, "High-Intensity Interval Training designed to maximise calorie burn and improve cardiovascular fitness.", "/images/gallery/hit_challenge.jpeg", "HIIT Training" },
                    { 2, "Improve flexibility, reduce stress and build mental clarity with guided yoga and mindfulness sessions.", "/images/gallery/yoga.jpeg", "Yoga & Mindfulness" },
                    { 3, "Progressive resistance training program tailored for all fitness levels.", "/images/gallery/meditation.jpeg", "Strength & Conditioning" }
                });

            migrationBuilder.InsertData(
                table: "GalleryItems",
                columns: new[] { "Id", "Caption", "Category", "ImageUrl" },
                values: new object[,]
                {
                    { 1, "Meditation Session", "yoga", "/images/gallery/meditation.jpeg" },
                    { 2, "Yoga Class", "yoga", "/images/gallery/yoga.jpeg" },
                    { 3, "HIIT Challenge", "events", "/images/gallery/hit_challenge.jpeg" }
                });

            migrationBuilder.InsertData(
                table: "MembershipPlans",
                columns: new[] { "Id", "Description", "Duration", "Price", "Title" },
                values: new object[,]
                {
                    { 1, "Free plan for APU students. Access to all gym facilities, group fitness classes, and basic resources.", 12, 0m, "Basic" },
                    { 2, "Monthly premium plan. Includes personal trainer sessions, AI diet & workout plans, and priority booking.", 1, 49.99m, "Premium" },
                    { 3, "Best value annual plan. All premium features plus exclusive events and a complimentary nutrition assessment.", 12, 399.99m, "Annual" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "GoogleId", "Name", "PasswordHash", "Role" },
                values: new object[] { 1, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@fitnesshub.com", null, "Admin", "$2a$11$K8v3m4VZoJVx7yw2Oz1lauBsq0C7MbKsZn2DqJPPl9z6xMNy3Af4G", "Admin" });

            migrationBuilder.CreateIndex(
                name: "IX_Payments_RegistrationId",
                table: "Payments",
                column: "RegistrationId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_UserId",
                table: "Payments",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_MembershipPlanId",
                table: "Registrations",
                column: "MembershipPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_Registrations_UserId",
                table: "Registrations",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlogPosts");

            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "FitnessPrograms");

            migrationBuilder.DropTable(
                name: "GalleryItems");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "Registrations");

            migrationBuilder.DropTable(
                name: "MembershipPlans");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
