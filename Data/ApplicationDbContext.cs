using BankApp.WebApi.Models.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BankApp.WebApi.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<BankAccount> BankAccounts { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Transfer> Transfers { get; set; }
    public DbSet<Beneficiary> Beneficiaries { get; set; }
    public DbSet<UserProfile> UserProfiles { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ApplicationUser to BankAccount relationship
        builder
            .Entity<ApplicationUser>()
            .HasMany(u => u.BankAccounts)
            .WithOne(b => b.User)
            .HasForeignKey(b => b.UserId)
            .IsRequired();

        //ApplicationUser to UserProfile relationship
        builder
            .Entity<ApplicationUser>()
            .HasMany(u => u.UserProfiles)
            .WithOne(up => up.User)
            .HasForeignKey(up => up.UserId);
            // .IsRequired(false);

        //ApplicationUser to Beneficiary relationship
        builder
            .Entity<ApplicationUser>()
            .HasMany(u => u.Beneficiaries)
            .WithOne(b => b.User)
            .HasForeignKey(b => b.UserId)
            .IsRequired();

        // Configure BankAccount
        builder.Entity<BankAccount>(ba =>
        {
            ba.HasKey(b => b.AccountId);
            ba.Property(b => b.Balance).HasColumnType("decimal(18, 2)");
            ba.HasOne(b => b.User)
                .WithMany(u => u.BankAccounts)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Cascade);
            ba.HasIndex(b => new { b.UserId, b.AccountType }).IsUnique();
            ba.HasIndex(b => b.AccountNumber).IsUnique();
        });

        // Configure UserProfile
        builder.Entity<UserProfile>(up =>
        {
            up.HasKey(u => u.ProfileId);
            up.HasOne(u => u.User)
                .WithMany(u => u.UserProfiles)
                .HasForeignKey(u => u.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Configure Transfer
        builder.Entity<Transfer>(tr =>
        {
            tr.HasKey(t => t.TransferId);
            tr.HasOne(t => t.SenderBankAccount)
                .WithMany(ba => ba.TransferSent)
                .HasForeignKey(t => t.SenderBankAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            tr.HasOne(t => t.ReceiverBankAccount)
                .WithMany(ba => ba.TransferReceived)
                .HasForeignKey(t => t.ReceiverBankAccountId)
                .OnDelete(DeleteBehavior.Restrict);
            tr.Property(t => t.Amount).HasColumnType("decimal(18, 2)");
            tr.Property(t => t.Narration).HasMaxLength(500);
            tr.Property(t => t.Reference).IsRequired();
            tr.HasIndex(t => t.Reference).IsUnique(false);
        });
    }
}


// // Configure Transaction
// builder.Entity<Transaction>(t =>
// {
//     t.HasKey(tr => tr.TransactionId);
//     t.Property(tr => tr.Amount).HasColumnType("decimal(18, 2)");
//     t.Property(tr => tr.NewBalance).HasColumnType("decimal(18, 2)");
//     t.Property(tr => tr.Description).HasMaxLength(500);
//     t.Property(tr => tr.ReferenceNumber).IsRequired();
//     t.HasOne(tr => tr.BankAccount)
//         .WithMany(ba => ba.Transactions)
//         .HasForeignKey(tr => tr.BankAccountId)
//         .OnDelete(DeleteBehavior.Cascade);
//     t.HasIndex(tr => tr.ReferenceNumber).IsUnique(false);
// });

// // Configure TransactionPin
// builder.Entity<TransactionPin>(tp =>
// {
//     tp.HasKey(t => t.TransactionPinId);
//     tp.HasOne(t => t.User)
//         .WithMany()
//         .HasForeignKey(t => t.UserId)
//         .OnDelete(DeleteBehavior.Cascade);
//     tp.HasOne(t => t.Transaction)
//         .WithMany()
//         .HasForeignKey(t => t.TransactionId)
//         .OnDelete(DeleteBehavior.Cascade);
// });

// // Configure Beneficiary
// builder.Entity<Beneficiary>(b =>
// {
//     b.HasKey(ben => ben.BeneficiaryId);
//     b.HasOne(ben => ben.User)
//         .WithMany(u => u.Beneficiaries)
//         .HasForeignKey(ben => ben.UserId)
//         .OnDelete(DeleteBehavior.Cascade);
//     b.HasIndex(ben => new { ben.UserId, ben.BeneficiaryAccountNumber }).IsUnique(false);
// });
