using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessHub.Migrations
{
    /// <inheritdoc />
    public partial class AddPlanFeaturesAndBadge : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Badge",
                table: "MembershipPlans",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Features",
                table: "MembershipPlans",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Limitations",
                table: "MembershipPlans",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Badge", "Description", "Features", "Limitations", "Title" },
                values: new object[] { "Free Forever", "Perfect for getting started. Access the gym facilities at off-peak hours and join four group classes a month at zero cost.", "Gym access (off-peak: 7am–12pm & 6pm–10pm)|4 group fitness classes per month|Locker & changing room access|Basic online fitness resources|Community forum & buddy system", "Personal trainer sessions|AI Workout & Diet Planner|Nutrition consultation|Guest passes|Priority class booking|Exclusive events & workshops", "Student Free" });

            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Badge", "Description", "Features", "Limitations" },
                values: new object[] { "Most Popular", "Serious about results? Get unlimited gym time, 2 PT sessions a month, and our full AI planner — the complete toolkit for real progress.", "Unlimited gym access (all hours, 7 days)|Unlimited group fitness classes|2 personal trainer sessions / month|Full AI Workout & Diet Planner|Monthly nutrition consultation|2 guest passes per month|Priority class & court booking|Locker & towel service", "Exclusive events & member workshops|Free branded merchandise|Membership freeze option|Dedicated success coach" });

            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Badge", "Description", "Features", "Limitations", "Title" },
                values: new object[] { "Best Value · Save 33%", "The ultimate commitment with the ultimate reward. Everything in Premium, unlimited PT, exclusive events, merch pack, and you pay just RM 33 per month.", "Everything in Premium, plus:|Unlimited personal trainer sessions|Quarterly body composition & nutrition assessment|4 guest passes per month|All exclusive member events & workshops|Free branded merchandise pack (T-shirt + bottle)|Membership freeze (up to 2 months/year)|Dedicated member success coach|Saves RM 200 vs month-to-month Premium", "", "Annual Elite" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Badge",
                table: "MembershipPlans");

            migrationBuilder.DropColumn(
                name: "Features",
                table: "MembershipPlans");

            migrationBuilder.DropColumn(
                name: "Limitations",
                table: "MembershipPlans");

            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Title" },
                values: new object[] { "Free plan for APU students. Access to all gym facilities, group fitness classes, and basic resources.", "Basic" });

            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Monthly premium plan. Includes personal trainer sessions, AI diet & workout plans, and priority booking.");

            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Description", "Title" },
                values: new object[] { "Best value annual plan. All premium features plus exclusive events and a complimentary nutrition assessment.", "Annual" });
        }
    }
}
