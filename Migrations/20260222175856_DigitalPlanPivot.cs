using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessHub.Migrations
{
    /// <inheritdoc />
    public partial class DigitalPlanPivot : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Features", "Limitations", "Title" },
                values: new object[] { "Start your digital fitness journey. Access our article library, training guides and basic tools — completely free, no card required.", "50+ fitness articles & study guides|BMI, calorie & macro calculator|Basic weekly workout templates|Community discussion forum|Mobile-friendly access", "AI Workout & Diet Coach|Premium video course library|Progress tracking dashboard|Downloadable PDF plans|Conversational AI Chat|Priority support", "Core" });

            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Features", "Limitations", "Price", "Title" },
                values: new object[] { "The complete digital training toolkit. 20+ structured video courses, a smart AI plan generator, progress tracking — everything you need to hit your goals.", "Everything in Core, plus:|20+ premium video courses (HIIT, Yoga, Calisthenics…)|AI Workout & Diet Plan generator (unlimited)|Progress tracking dashboard|Downloadable PDF plans|Ad-free experience|Email priority support", "Conversational AI Chat|Dynamic weekly plan re-generation|Premium performance analytics", 9.99m, "Pro" });

            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Badge", "Description", "Duration", "Features", "Price", "Title" },
                values: new object[] { "Best Value", "Your personal AI coach, always on. A reactive, conversational AI that adapts your plan weekly, answers any fitness question instantly, and grows with you.", 1, "Everything in Pro, plus:|Conversational AI Chat (ask anything, anytime)|Dynamic weekly plan re-generation|Premium performance analytics dashboard|Priority 1-on-1 email coaching|Early access to new features", 19.99m, "Elite AI Coach" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "Features", "Limitations", "Title" },
                values: new object[] { "Perfect for getting started. Access the gym facilities at off-peak hours and join four group classes a month at zero cost.", "Gym access (off-peak: 7am–12pm & 6pm–10pm)|4 group fitness classes per month|Locker & changing room access|Basic online fitness resources|Community forum & buddy system", "Personal trainer sessions|AI Workout & Diet Planner|Nutrition consultation|Guest passes|Priority class booking|Exclusive events & workshops", "Student Free" });

            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Features", "Limitations", "Price", "Title" },
                values: new object[] { "Serious about results? Get unlimited gym time, 2 PT sessions a month, and our full AI planner — the complete toolkit for real progress.", "Unlimited gym access (all hours, 7 days)|Unlimited group fitness classes|2 personal trainer sessions / month|Full AI Workout & Diet Planner|Monthly nutrition consultation|2 guest passes per month|Priority class & court booking|Locker & towel service", "Exclusive events & member workshops|Free branded merchandise|Membership freeze option|Dedicated success coach", 49.99m, "Premium" });

            migrationBuilder.UpdateData(
                table: "MembershipPlans",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Badge", "Description", "Duration", "Features", "Price", "Title" },
                values: new object[] { "Best Value · Save 33%", "The ultimate commitment with the ultimate reward. Everything in Premium, unlimited PT, exclusive events, merch pack, and you pay just RM 33 per month.", 12, "Everything in Premium, plus:|Unlimited personal trainer sessions|Quarterly body composition & nutrition assessment|4 guest passes per month|All exclusive member events & workshops|Free branded merchandise pack (T-shirt + bottle)|Membership freeze (up to 2 months/year)|Dedicated member success coach|Saves RM 200 vs month-to-month Premium", 399.99m, "Annual Elite" });
        }
    }
}
