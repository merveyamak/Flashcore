using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Flashcore.Data.Migrations
{
    /// <inheritdoc />
    public partial class UniqueUserCardProgressPerCard : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserCardProgresses_AppUserId",
                table: "UserCardProgresses");

            migrationBuilder.Sql("""
                IF OBJECT_ID(N'[FlashCardProgresses]', N'U') IS NOT NULL
                BEGIN
                    ;WITH RankedProgress AS
                    (
                        SELECT legacy.*,
                            ROW_NUMBER() OVER (
                                PARTITION BY legacy.UserId, legacy.FlashCardId
                                ORDER BY COALESCE(legacy.LastReviewedAt, legacy.CreatedDate) DESC, legacy.Id DESC
                            ) AS RowNumber
                        FROM [FlashCardProgresses] AS legacy
                    )
                    INSERT INTO [UserCardProgresses]
                        ([AppUserId], [FlashCardId], [EaseFactor], [Interval], [Repetition],
                         [NextReviewDate], [TimesReviewed], [CreatedDate], [IsActive])
                    SELECT legacy.[UserId], legacy.[FlashCardId], legacy.[EaseFactor],
                        legacy.[IntervalDays], legacy.[Repetitions], legacy.[NextReviewDate],
                        0, legacy.[CreatedDate], legacy.[IsActive]
                    FROM RankedProgress AS legacy
                    WHERE legacy.RowNumber = 1
                        AND EXISTS (SELECT 1 FROM [AspNetUsers] AS users WHERE users.[Id] = legacy.[UserId])
                        AND EXISTS (SELECT 1 FROM [FlashCards] AS cards WHERE cards.[Id] = legacy.[FlashCardId])
                        AND NOT EXISTS
                        (
                            SELECT 1 FROM [UserCardProgresses] AS currentProgress
                            WHERE currentProgress.[AppUserId] = legacy.[UserId]
                                AND currentProgress.[FlashCardId] = legacy.[FlashCardId]
                        );
                END
                """);

            migrationBuilder.CreateIndex(
                name: "IX_UserCardProgresses_AppUserId_FlashCardId",
                table: "UserCardProgresses",
                columns: new[] { "AppUserId", "FlashCardId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_UserCardProgresses_AppUserId_FlashCardId",
                table: "UserCardProgresses");

            migrationBuilder.CreateIndex(
                name: "IX_UserCardProgresses_AppUserId",
                table: "UserCardProgresses",
                column: "AppUserId");
        }
    }
}
