
using Claims.Api.Data;
using Claims.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ClaimsDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");
app.UseAuthorization();

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClaimsDbContext>();

    db.Database.EnsureCreated();

    // Create Documents table if it doesn't already exist.
    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "Documents" (
            "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
            "ClaimId" INTEGER NOT NULL,
            "FileName" TEXT NOT NULL,
            "StoredFileName" TEXT NOT NULL,
            "ContentType" TEXT NOT NULL,
            "FileSize" INTEGER NOT NULL,
            "UploadedAt" TEXT NOT NULL,
            FOREIGN KEY ("ClaimId") REFERENCES "Claims" ("Id") ON DELETE CASCADE
        );

        CREATE INDEX IF NOT EXISTS "IX_Documents_ClaimId"
        ON "Documents" ("ClaimId");
        """);

    // Create RepairerMessages table if it doesn't already exist.
    db.Database.ExecuteSqlRaw("""
        CREATE TABLE IF NOT EXISTS "RepairerMessages" (
            "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
            "ClaimId" INTEGER NOT NULL,
            "RepairerName" TEXT NOT NULL,
            "Subject" TEXT NOT NULL,
            "Message" TEXT NOT NULL,
            "Direction" TEXT NOT NULL,
            "SentAt" TEXT NOT NULL,
            FOREIGN KEY ("ClaimId") REFERENCES "Claims" ("Id") ON DELETE CASCADE
        );

        CREATE INDEX IF NOT EXISTS "IX_RepairerMessages_ClaimId"
        ON "RepairerMessages" ("ClaimId");
        """);

    // Insert sample claims only when the database is empty.
    if (!db.Claims.Any())
    {
        db.Claims.AddRange(
            new Claim
            {
                ClaimNumber = "CLM-2026-001",
                PolicyholderName = "James Anderson",
                ClaimType = "Auto",
                DateSubmitted = DateTime.UtcNow.AddDays(-2),
                Amount = 12500,
                Status = "Pending Review",
                Description = "Vehicle collision claim.",
                AssignedAdjuster = "Sarah Johnson",
                RepairerName = "AutoCare Repairs"
            },
            new Claim
            {
                ClaimNumber = "CLM-2026-002",
                PolicyholderName = "Emily Carter",
                ClaimType = "Home",
                DateSubmitted = DateTime.UtcNow.AddDays(-5),
                Amount = 28000,
                Status = "In Progress",
                Description = "Water damage to kitchen.",
                AssignedAdjuster = "Michael Brown",
                RepairerName = "Premier Home Repairs"
            },
            new Claim
            {
                ClaimNumber = "CLM-2026-003",
                PolicyholderName = "Robert Wilson",
                ClaimType = "Auto",
                DateSubmitted = DateTime.UtcNow.AddDays(-8),
                Amount = 8500,
                Status = "Resolved",
                Description = "Minor vehicle damage.",
                AssignedAdjuster = "Sarah Johnson",
                RepairerName = "City Auto Works"
            }
        );

        db.SaveChanges();
    }
}

app.Run();
