using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Ord.EF.Models;

namespace Ord.EF.Data;

public partial class OrdOracleContext : DbContext
{
    public OrdOracleContext(DbContextOptions<OrdOracleContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Address> Address { get; set; }

    public virtual DbSet<AspNetRoleClaims> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetRoleClaims1> AspNetRoleClaims1 { get; set; }

    public virtual DbSet<AspNetRoles> AspNetRoles { get; set; }

    public virtual DbSet<AspNetRoles1> AspNetRoles1 { get; set; }

    public virtual DbSet<AspNetUserClaims> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserClaims1> AspNetUserClaims1 { get; set; }

    public virtual DbSet<AspNetUserLogins> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserLogins1> AspNetUserLogins1 { get; set; }

    public virtual DbSet<AspNetUserPasskeys> AspNetUserPasskeys { get; set; }

    public virtual DbSet<AspNetUserPasskeys1> AspNetUserPasskeys1 { get; set; }

    public virtual DbSet<AspNetUserTokens> AspNetUserTokens { get; set; }

    public virtual DbSet<AspNetUserTokens1> AspNetUserTokens1 { get; set; }

    public virtual DbSet<AspNetUsers> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUsers1> AspNetUsers1 { get; set; }

    public virtual DbSet<Category> Category { get; set; }

    public virtual DbSet<CategoryType> CategoryType { get; set; }

    public virtual DbSet<Course> Course { get; set; }

    public virtual DbSet<Customer> Customer { get; set; }

    public virtual DbSet<CustomerAddress> CustomerAddress { get; set; }

    public virtual DbSet<Employer> Employer { get; set; }

    public virtual DbSet<Enrollment> Enrollment { get; set; }

    public virtual DbSet<Grade> Grade { get; set; }

    public virtual DbSet<GradeConversion> GradeConversion { get; set; }

    public virtual DbSet<GradeType> GradeType { get; set; }

    public virtual DbSet<GradeTypeWeight> GradeTypeWeight { get; set; }

    public virtual DbSet<Instructor> Instructor { get; set; }

    public virtual DbSet<InstructorAddress> InstructorAddress { get; set; }

    public virtual DbSet<Location> Location { get; set; }

    public virtual DbSet<OrderLine> OrderLine { get; set; }

    public virtual DbSet<OrderStatus> OrderStatus { get; set; }

    public virtual DbSet<Orders> Orders { get; set; }

    public virtual DbSet<Product> Product { get; set; }

    public virtual DbSet<ProductCategory> ProductCategory { get; set; }

    public virtual DbSet<ProductPrice> ProductPrice { get; set; }

    public virtual DbSet<Section> Section { get; set; }

    public virtual DbSet<SectionLocation> SectionLocation { get; set; }

    public virtual DbSet<Student> Student { get; set; }

    public virtual DbSet<StudentAddress> StudentAddress { get; set; }

    public virtual DbSet<StudentEmployer> StudentEmployer { get; set; }

    public virtual DbSet<VwProductMaxPriceIncrease> VwProductMaxPriceIncrease { get; set; }

    public virtual DbSet<VwProductPrice> VwProductPrice { get; set; }

    public virtual DbSet<Zip> Zip { get; set; }

    public virtual DbSet<Zipcode> Zipcode { get; set; }

    public virtual DbSet<ZipcodeLoad> ZipcodeLoad { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("UD_ANGELJ")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<Address>(entity =>
        {
            entity.HasKey(e => e.AddressId).HasName("ADDRESS_PK");

            entity.Property(e => e.AddressId).ValueGeneratedOnAdd();
            entity.Property(e => e.AddressCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.AddressCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.AddressUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.AddressUpdtId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.AddressZipcodeNavigation).WithMany(p => p.Address)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ADDRESS_FK1");
        });

        modelBuilder.Entity<AspNetUserPasskeys>(entity =>
        {
            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserPasskeys).HasConstraintName("FK_ASP_NET_USER_PASSKEYS_ASP_NET_USERS_USERID");
        });

        modelBuilder.Entity<AspNetUsers>(entity =>
        {
            entity.HasMany(d => d.Role).WithMany(p => p.User)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRoles",
                    r => r.HasOne<AspNetRoles>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUsers>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("ASP_NET_USER_ROLES");
                        j.HasIndex(new[] { "RoleId" }, "IX_ASP_NET_USER_ROLES_ROLE_ID");
                        j.IndexerProperty<string>("UserId").HasColumnName("USER_ID");
                        j.IndexerProperty<string>("RoleId").HasColumnName("ROLE_ID");
                    });
        });

        modelBuilder.Entity<AspNetUsers1>(entity =>
        {
            entity.HasMany(d => d.Role).WithMany(p => p.User)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRoles1",
                    r => r.HasOne<AspNetRoles1>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUsers1>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.ToTable("AspNetUserRoles");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("CATEGORY_PK");

            entity.Property(e => e.CategoryId).ValueGeneratedOnAdd();
            entity.Property(e => e.CategoryCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.CategoryCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.CategoryUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.CategoryUpdtId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.CategoryCategoryType).WithMany(p => p.Category).HasConstraintName("CATEGORY_FK2");

            entity.HasOne(d => d.CategoryPrntCategory).WithMany(p => p.InverseCategoryPrntCategory).HasConstraintName("CATEGORY_FK1");
        });

        modelBuilder.Entity<CategoryType>(entity =>
        {
            entity.HasKey(e => e.CategoryTypeId).HasName("CATEGORY_TYPE_PK");

            entity.Property(e => e.CategoryTypeId).ValueGeneratedOnAdd();
            entity.Property(e => e.CategoryTypeCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.CategoryTypeCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.CategoryTypeUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.CategoryTypeUpdtId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Course>(entity =>
        {
            entity.HasKey(e => e.CourseGuid).HasName("COURSE_PK");

            entity.HasOne(d => d.Prerequisite).WithMany(p => p.InversePrerequisite).HasConstraintName("COURSE_FK1");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("CUSTOMER_PK");

            entity.Property(e => e.CustomerId).ValueGeneratedOnAdd();
            entity.Property(e => e.CustomerCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.CustomerCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.CustomerUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.CustomerUpdtId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<CustomerAddress>(entity =>
        {
            entity.HasKey(e => e.CustomerAddressId).HasName("CUSTOMER_ADDRESS_PK");

            entity.Property(e => e.CustomerAddressId).ValueGeneratedOnAdd();
            entity.Property(e => e.CustomerAddressCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.CustomerAddressCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.CustomerAddressUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.CustomerAddressUpdtId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.CustomerAddressAddress).WithMany(p => p.CustomerAddress)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CUSTOMER_ADDRESS_FK2");

            entity.HasOne(d => d.CustomerAddressCustomer).WithMany(p => p.CustomerAddress)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CUSTOMER_ADDRESS_FK1");
        });

        modelBuilder.Entity<Employer>(entity =>
        {
            entity.HasKey(e => e.EmployerGuid).HasName("EMPLOYER_PK");
        });

        modelBuilder.Entity<Enrollment>(entity =>
        {
            entity.HasKey(e => e.EnrollmentGuid).HasName("ENROLLMENT_PK");

            entity.HasOne(d => d.Section).WithMany(p => p.Enrollment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ENROLLMENT_FK1");

            entity.HasOne(d => d.Student).WithMany(p => p.Enrollment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ENROLLMENT_FK2");
        });

        modelBuilder.Entity<Grade>(entity =>
        {
            entity.HasKey(e => e.GradeGuid).HasName("GRADE_PK");

            entity.HasOne(d => d.GradeType).WithMany(p => p.Grade)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("GRADE_FK1");
        });

        modelBuilder.Entity<GradeConversion>(entity =>
        {
            entity.HasKey(e => e.GradeConversionGuid).HasName("GRADE_CONVERSION_PK");
        });

        modelBuilder.Entity<GradeType>(entity =>
        {
            entity.HasKey(e => e.GradeTypeGuid).HasName("GRADE_TYPE_PK");

            entity.Property(e => e.GradeTypeCode).IsFixedLength();
        });

        modelBuilder.Entity<GradeTypeWeight>(entity =>
        {
            entity.HasKey(e => e.GradeTypeWeightGuid).HasName("GRADE_TYPE_WEIGHT_PK");

            entity.Property(e => e.DropLowest).IsFixedLength();

            entity.HasOne(d => d.GradeType).WithMany(p => p.GradeTypeWeight)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("GRADE_TYPE_WEIGHT_FK2");
        });

        modelBuilder.Entity<Instructor>(entity =>
        {
            entity.HasKey(e => e.InstructorGuid).HasName("INSTRUCTOR_PK");
        });

        modelBuilder.Entity<InstructorAddress>(entity =>
        {
            entity.HasKey(e => e.InstructorAddressGuid).HasName("INSTRUCTOR_ADDRESS_PK");
        });

        modelBuilder.Entity<Location>(entity =>
        {
            entity.HasKey(e => e.LocationGuid).HasName("LOCATION_PK");
        });

        modelBuilder.Entity<OrderLine>(entity =>
        {
            entity.HasKey(e => e.OrderLineId).HasName("ORDER_LINE_PK");

            entity.Property(e => e.OrderLineId).ValueGeneratedOnAdd();
            entity.Property(e => e.OrderLineCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.OrderLineCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.OrderLineUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.OrderLineUpdtId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.OrderLineOrder).WithMany(p => p.OrderLine)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ORDER_LINE_FK1");

            entity.HasOne(d => d.OrderLineProduct).WithMany(p => p.OrderLine)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ORDER_LINE_FK2");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.HasKey(e => e.OrderStatusId).HasName("ORDER_STATUS_PK");

            entity.Property(e => e.OrderStatusId).ValueGeneratedOnAdd();
            entity.Property(e => e.OrderStatusCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.OrderStatusCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.OrderStatusUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.OrderStatusUpdtId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Orders>(entity =>
        {
            entity.HasKey(e => e.OrdersId).HasName("ORDERS_PK");

            entity.Property(e => e.OrdersId).ValueGeneratedOnAdd();
            entity.Property(e => e.OrdersCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.OrdersCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.OrdersUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.OrdersUpdtId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PRODUCT_PK");

            entity.Property(e => e.ProductId).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductUpdtId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(e => e.ProductCategoryId).HasName("PRODUCT_CATEGORY_PK");

            entity.Property(e => e.ProductCategoryId).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductCategoryCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductCategoryCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductCategoryUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductCategoryUpdtId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.ProductCategoryCategory).WithMany(p => p.ProductCategory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PRODUCT_CATEGORY_FK2");

            entity.HasOne(d => d.ProductCategoryProduct).WithMany(p => p.ProductCategory)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PRODUCT_CATEGORY_FK1");
        });

        modelBuilder.Entity<ProductPrice>(entity =>
        {
            entity.HasKey(e => e.ProductPriceId).HasName("PRODUCT_PRICE_PK");

            entity.Property(e => e.ProductPriceId).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductPriceCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductPriceCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductPriceUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.ProductPriceUpdtId).ValueGeneratedOnAdd();

            entity.HasOne(d => d.ProductPriceProduct).WithMany(p => p.ProductPrice)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PRODUCT_PRICE_FK1");
        });

        modelBuilder.Entity<Section>(entity =>
        {
            entity.HasKey(e => e.SectionGuid).HasName("SECTION_PK");

            entity.HasOne(d => d.Course).WithMany(p => p.Section)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SECTION_FK1");
        });

        modelBuilder.Entity<SectionLocation>(entity =>
        {
            entity.HasKey(e => e.SectionLocationGuid).HasName("SECTION_LOCATION_PK");

            entity.HasOne(d => d.Location).WithMany(p => p.SectionLocation)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("SECTION_LOCATION_FK2");
        });

        modelBuilder.Entity<Student>(entity =>
        {
            entity.HasKey(e => e.StudentGuid).HasName("STUDENT_PK");
        });

        modelBuilder.Entity<StudentAddress>(entity =>
        {
            entity.HasKey(e => e.StudentAddressGuid).HasName("STUDENT_ADDRESS_PK");
        });

        modelBuilder.Entity<StudentEmployer>(entity =>
        {
            entity.HasKey(e => e.StudentEmployerGuid).HasName("STUDENT_EMPLOYER_PK");

            entity.HasOne(d => d.Employer).WithMany(p => p.StudentEmployer)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("STUDENT_EMPLOYER_FK1");
        });

        modelBuilder.Entity<VwProductMaxPriceIncrease>(entity =>
        {
            entity.ToView("VW_PRODUCT_MAX_PRICE_INCREASE");
        });

        modelBuilder.Entity<VwProductPrice>(entity =>
        {
            entity.ToView("VW_PRODUCT_PRICE");
        });

        modelBuilder.Entity<Zip>(entity =>
        {
            entity.HasKey(e => e.Zipcode).HasName("ZIP_PK");

            entity.Property(e => e.ZipCrtdDt).ValueGeneratedOnAdd();
            entity.Property(e => e.ZipCrtdId).ValueGeneratedOnAdd();
            entity.Property(e => e.ZipUpdtDt).ValueGeneratedOnAdd();
            entity.Property(e => e.ZipUpdtId).ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Zipcode>(entity =>
        {
            entity.HasKey(e => e.ZipcodeGuid).HasName("ZIPCODE_PK");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
