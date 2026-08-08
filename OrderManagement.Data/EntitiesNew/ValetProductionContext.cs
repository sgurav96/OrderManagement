using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace OrderManagement.Data.EntitiesNew;

public partial class ValetProductionContext : DbContext
{
    public ValetProductionContext()
    {
    }

    public ValetProductionContext(DbContextOptions<ValetProductionContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AccModule> AccModules { get; set; }

    public virtual DbSet<AccessControl> AccessControls { get; set; }

    public virtual DbSet<Attachment> Attachments { get; set; }

    public virtual DbSet<AuditLog> AuditLogs { get; set; }

    public virtual DbSet<AuditPropertyConfiguration> AuditPropertyConfigurations { get; set; }

    public virtual DbSet<BreakHistory> BreakHistories { get; set; }

    public virtual DbSet<CashierStation> CashierStations { get; set; }

    public virtual DbSet<Country> Countries { get; set; }

    public virtual DbSet<Culture> Cultures { get; set; }

    public virtual DbSet<Currency> Currencies { get; set; }

    public virtual DbSet<Discount> Discounts { get; set; }

    public virtual DbSet<DiscountDetail> DiscountDetails { get; set; }

    public virtual DbSet<EmailNotificationTemplate> EmailNotificationTemplates { get; set; }

    public virtual DbSet<ExceptionLog> ExceptionLogs { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<ForgotPasswordToken> ForgotPasswordTokens { get; set; }

    public virtual DbSet<GeneratedTicketHistory> GeneratedTicketHistories { get; set; }

    public virtual DbSet<Holiday> Holidays { get; set; }

    public virtual DbSet<InvoiceDetail> InvoiceDetails { get; set; }

    public virtual DbSet<InvoicePayment> InvoicePayments { get; set; }

    public virtual DbSet<InvoicePaymentDist> InvoicePaymentDists { get; set; }

    public virtual DbSet<InvoiceState> InvoiceStates { get; set; }

    public virtual DbSet<InvoiceSummary> InvoiceSummaries { get; set; }

    public virtual DbSet<InvoiceTax> InvoiceTaxes { get; set; }

    public virtual DbSet<MemberTransaction> MemberTransactions { get; set; }

    public virtual DbSet<MenuGroupMaster> MenuGroupMasters { get; set; }

    public virtual DbSet<MenuSubGroupMaster> MenuSubGroupMasters { get; set; }

    public virtual DbSet<MerchantDiscount> MerchantDiscounts { get; set; }

    public virtual DbSet<MerchantDiscountRelation> MerchantDiscountRelations { get; set; }

    public virtual DbSet<MerchantSite> MerchantSites { get; set; }

    public virtual DbSet<OperatorAccess> OperatorAccesses { get; set; }

    public virtual DbSet<OperatorMaster> OperatorMasters { get; set; }

    public virtual DbSet<Payment> Payments { get; set; }

    public virtual DbSet<Provider> Providers { get; set; }

    public virtual DbSet<PushNotification> PushNotifications { get; set; }

    public virtual DbSet<RateDef> RateDefs { get; set; }

    public virtual DbSet<RateDefDtl> RateDefDtls { get; set; }

    public virtual DbSet<Resident> Residents { get; set; }

    public virtual DbSet<ResidentMember> ResidentMembers { get; set; }

    public virtual DbSet<ResidentVehicle> ResidentVehicles { get; set; }

    public virtual DbSet<ServicePoint> ServicePoints { get; set; }

    public virtual DbSet<SiteDiscountRelation> SiteDiscountRelations { get; set; }

    public virtual DbSet<SiteMaster> SiteMasters { get; set; }

    public virtual DbSet<SiteShift> SiteShifts { get; set; }

    public virtual DbSet<SiteTaxis> SiteTaxes { get; set; }

    public virtual DbSet<State> States { get; set; }

    public virtual DbSet<SystemUser> SystemUsers { get; set; }

    public virtual DbSet<SystemUserForgotPasswordToken> SystemUserForgotPasswordTokens { get; set; }

    public virtual DbSet<SystemUserType> SystemUserTypes { get; set; }

    public virtual DbSet<TariffDef> TariffDefs { get; set; }

    public virtual DbSet<TariffDefDtl> TariffDefDtls { get; set; }

    public virtual DbSet<TaxTbl> TaxTbls { get; set; }

    public virtual DbSet<TicketNumberSequence> TicketNumberSequences { get; set; }

    public virtual DbSet<TicketTariffActivation> TicketTariffActivations { get; set; }

    public virtual DbSet<TicketTemplate> TicketTemplates { get; set; }

    public virtual DbSet<TicketType> TicketTypes { get; set; }

    public virtual DbSet<TicketTypeTariff> TicketTypeTariffs { get; set; }

    public virtual DbSet<Transaction> Transactions { get; set; }

    public virtual DbSet<TransactionPayment> TransactionPayments { get; set; }

    public virtual DbSet<TransactionTaxDetail> TransactionTaxDetails { get; set; }

    public virtual DbSet<UnitParkingAssignment> UnitParkingAssignments { get; set; }

    public virtual DbSet<UserCheckinHistory> UserCheckinHistories { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<UserShiftSession> UserShiftSessions { get; set; }

    public virtual DbSet<UserSite> UserSites { get; set; }

    public virtual DbSet<ValidationSticker> ValidationStickers { get; set; }

    public virtual DbSet<VehicleColor> VehicleColors { get; set; }

    public virtual DbSet<VehicleMake> VehicleMakes { get; set; }

    public virtual DbSet<VehicleModel> VehicleModels { get; set; }

    public virtual DbSet<VehicleRequest> VehicleRequests { get; set; }

    public virtual DbSet<WpspaymentDatum> WpspaymentData { get; set; }

    public virtual DbSet<WpstransactionDatum> WpstransactionData { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AccModule>(entity =>
        {
            entity.HasKey(e => e.ModuleId).HasFillFactor(85);

            entity.Property(e => e.IsLogged).IsFixedLength();
            entity.Property(e => e.IsSubMenu).HasDefaultValue(false);
        });

        modelBuilder.Entity<AccessControl>(entity =>
        {
            entity.HasKey(e => e.AccessControlId).HasFillFactor(85);
        });

        modelBuilder.Entity<AuditPropertyConfiguration>(entity =>
        {
            entity.HasKey(e => e.AuditPropertyConfigurationId).IsClustered(false);
        });

        modelBuilder.Entity<Country>(entity =>
        {
            entity.HasKey(e => e.CountryId).HasFillFactor(85);
        });

        modelBuilder.Entity<Culture>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Culture__3214EC070EA330E9");
        });

        modelBuilder.Entity<Currency>(entity =>
        {
            entity.Property(e => e.CurrencyCode).IsFixedLength();
            entity.Property(e => e.CurrencyId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Discount>(entity =>
        {
            entity.HasKey(e => e.DiscountId).HasName("PK_DiscValidationDef");
        });

        modelBuilder.Entity<EmailNotificationTemplate>(entity =>
        {
            entity.HasOne(d => d.Site).WithMany(p => p.EmailNotificationTemplates)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_EmailNotificationTemplate_SiteMaster");
        });

        modelBuilder.Entity<ExceptionLog>(entity =>
        {
            entity.HasKey(e => e.ExceptionId)
                .HasName("PK_Exception_Tbl")
                .HasFillFactor(85);
        });

        modelBuilder.Entity<ForgotPasswordToken>(entity =>
        {
            entity.HasKey(e => e.Token).HasName("PK_ResetPasswordToken");

            entity.Property(e => e.Token).ValueGeneratedNever();
        });

        modelBuilder.Entity<Holiday>(entity =>
        {
            entity.HasKey(e => e.Id).HasFillFactor(85);

            entity.Property(e => e.EveryYear).IsFixedLength();
            entity.Property(e => e.Type).IsFixedLength();
        });

        modelBuilder.Entity<MemberTransaction>(entity =>
        {
            entity.HasOne(d => d.Member).WithMany(p => p.MemberTransactions)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MemberTransactions_ResidentMembers");
        });

        modelBuilder.Entity<MenuGroupMaster>(entity =>
        {
            entity.Property(e => e.MenuGroupId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<MenuSubGroupMaster>(entity =>
        {
            entity.Property(e => e.MenuSubGroupId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<MerchantDiscount>(entity =>
        {
            entity.HasKey(e => e.MerchantDiscountId).HasName("PK_TicketDiscounts");
        });

        modelBuilder.Entity<MerchantDiscountRelation>(entity =>
        {
            entity.HasKey(e => e.MerchantDiscountId).HasName("PK__Merchant__AE20EC3724927208");
        });

        modelBuilder.Entity<OperatorAccess>(entity =>
        {
            entity.HasKey(e => e.OperatorAccessId).HasFillFactor(85);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasOne(d => d.Transaction).WithMany(p => p.Payments)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Payment_Transaction");
        });

        modelBuilder.Entity<Provider>(entity =>
        {
            entity.HasKey(e => e.ProviderId)
                .HasName("PK_Processor")
                .HasFillFactor(85);
        });

        modelBuilder.Entity<RateDef>(entity =>
        {
            entity.HasKey(e => e.RateDefId).HasFillFactor(85);
        });

        modelBuilder.Entity<RateDefDtl>(entity =>
        {
            entity.HasKey(e => e.RateDtlId).HasFillFactor(85);

            entity.HasOne(d => d.RateDef).WithMany(p => p.RateDefDtls).HasConstraintName("FK_ratedefdtls_ratedef");
        });

        modelBuilder.Entity<Resident>(entity =>
        {
            entity.Property(e => e.AccountFlag).HasDefaultValue(1);
            entity.Property(e => e.RevenueType).HasDefaultValue(2);

            entity.HasOne(d => d.Operator).WithMany(p => p.Residents)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Resident_OperatorMaster");
        });

        modelBuilder.Entity<ResidentMember>(entity =>
        {
            entity.HasOne(d => d.Resident).WithMany(p => p.ResidentMembers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ResidentMembers_Resident");
        });

        modelBuilder.Entity<ResidentVehicle>(entity =>
        {
            entity.HasOne(d => d.Member).WithMany(p => p.ResidentVehicles)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ResidentVehicles_ResidentMembers");
        });

        modelBuilder.Entity<SiteShift>(entity =>
        {
            entity.HasKey(e => e.ShiftId).HasName("PK_Shift");

            entity.HasOne(d => d.Site).WithMany(p => p.SiteShifts)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SiteShift_SiteMaster");
        });

        modelBuilder.Entity<SiteTaxis>(entity =>
        {
            entity.HasKey(e => e.SiteTaxesId).HasFillFactor(85);
        });

        modelBuilder.Entity<State>(entity =>
        {
            entity.HasKey(e => e.StateId).HasFillFactor(85);
        });

        modelBuilder.Entity<SystemUser>(entity =>
        {
            entity.HasKey(e => e.SystemUserId).HasName("PK__SystemUs__8788C2954316F928");

            entity.Property(e => e.CultureId).HasDefaultValue(1);

            entity.HasOne(d => d.Operator).WithMany(p => p.SystemUsers).HasConstraintName("FK_SystemUser_OperatorMaster");

            entity.HasOne(d => d.SystemUserType).WithMany(p => p.SystemUsers).HasConstraintName("FK_SystemUser_SystemUserType");

            entity.HasOne(d => d.UserRole).WithMany(p => p.SystemUsers).HasConstraintName("FK_SystemUser_UserRole");
        });

        modelBuilder.Entity<SystemUserForgotPasswordToken>(entity =>
        {
            entity.Property(e => e.Token).ValueGeneratedNever();

            entity.HasOne(d => d.SystemUser).WithMany(p => p.SystemUserForgotPasswordTokens)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SystemUserForgotPasswordToken_SystemUser");
        });

        modelBuilder.Entity<SystemUserType>(entity =>
        {
            entity.HasKey(e => e.SystemUserTypeId).HasName("PK__SystemUs__73D793A646E78A0C");
        });

        modelBuilder.Entity<TariffDef>(entity =>
        {
            entity.HasKey(e => e.TariffId).HasFillFactor(85);
        });

        modelBuilder.Entity<TariffDefDtl>(entity =>
        {
            entity.HasKey(e => e.SrNo).HasFillFactor(85);

            entity.HasOne(d => d.Tariff).WithMany(p => p.TariffDefDtls).HasConstraintName("FK_TariffDefDtls_TariffDef");
        });

        modelBuilder.Entity<TaxTbl>(entity =>
        {
            entity.HasKey(e => e.TaxId).HasFillFactor(85);
        });

        modelBuilder.Entity<TicketNumberSequence>(entity =>
        {
            entity.HasKey(e => e.TicketNumberSequenceId).HasName("PK__TicketNu__592DB3E45070F446");
        });

        modelBuilder.Entity<TicketTariffActivation>(entity =>
        {
            entity.HasKey(e => e.TicketTariffId).HasName("PK__TicketTa__B559C4243A4CA8FD");
        });

        modelBuilder.Entity<TicketTemplate>(entity =>
        {
            entity.HasOne(d => d.Site).WithMany(p => p.TicketTemplates)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketTemplate_SiteMaster");

            entity.HasOne(d => d.TicketType).WithMany(p => p.TicketTemplates)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_TicketTemplate_TicketType");
        });

        modelBuilder.Entity<TicketTypeTariff>(entity =>
        {
            entity.HasKey(e => e.TicketTypeTariffId).HasName("PK_TicketTypeTariffRelation");
        });

        modelBuilder.Entity<TransactionPayment>(entity =>
        {
            entity.Property(e => e.TransactionPaymentId).HasDefaultValueSql("(newid())", "DF_TransactionPayment_TransactionPaymentId");
        });

        modelBuilder.Entity<UserCheckinHistory>(entity =>
        {
            entity.HasKey(e => e.UserCheckinId).HasName("PK__UserChec__72E327B8503BEA1C");

            entity.HasOne(d => d.User).WithMany(p => p.UserCheckinHistories)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserCheckinHistory_SystemUser");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.UserRoleId).HasName("PK__UserRole__3D978A355DCAEF64");
        });

        modelBuilder.Entity<UserSite>(entity =>
        {
            entity.Property(e => e.DateCreatedUtc).HasDefaultValueSql("(getutcdate())");
        });

        modelBuilder.Entity<ValidationSticker>(entity =>
        {
            entity.HasKey(e => e.ValidationStickerId).HasName("PK__Validati__473AEEE42A164134");

            entity.HasOne(d => d.Member).WithMany(p => p.ValidationStickers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ValidationStickers_ResidentMembers");

            entity.HasOne(d => d.Validation).WithMany(p => p.ValidationStickers)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Validatio__Valid__2BFE89A6");
        });

        modelBuilder.Entity<VehicleMake>(entity =>
        {
            entity.Property(e => e.DateCreatedUtc).HasDefaultValue(new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
            entity.Property(e => e.Status).HasDefaultValue(true);
        });

        modelBuilder.Entity<VehicleModel>(entity =>
        {
            entity.Property(e => e.DateCreatedUtc).HasDefaultValue(new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
            entity.Property(e => e.Status).HasDefaultValue(true);

            entity.HasOne(d => d.Make).WithMany(p => p.VehicleModels)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_VehicleModel_VehicleMake");
        });

        modelBuilder.Entity<VehicleRequest>(entity =>
        {
            entity.HasKey(e => e.VehicleRequestId).HasName("PK_ValetRequest");
        });

        modelBuilder.Entity<WpstransactionDatum>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_WPSTransactionData_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
