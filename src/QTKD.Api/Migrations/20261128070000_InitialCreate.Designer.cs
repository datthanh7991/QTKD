using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using QTKD.Api.Data;

namespace QTKD.Api.Migrations;

[DbContext(typeof(QtkdDbContext))]
[Migration("20261128070000_InitialCreate")]
public partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
        modelBuilder.HasAnnotation("ProductVersion", "10.0.4")
            .HasAnnotation("Relational:MaxIdentifierLength", 63);
        NpgsqlModelBuilderExtensions.UseIdentityByDefaultColumns(modelBuilder);

        modelBuilder.Entity("QTKD.Api.Models.Customer", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
            b.Property<string>("Name").IsRequired().HasMaxLength(200).HasColumnType("character varying(200)");
            b.Property<string>("Status").IsRequired().HasMaxLength(32).HasColumnType("character varying(32)");
            b.HasKey("Id");
            b.ToTable("Customers");
        });

        modelBuilder.Entity("QTKD.Api.Models.Contract", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
            b.Property<string>("ContractNo").IsRequired().HasMaxLength(50).HasColumnType("character varying(50)");
            b.Property<int>("CustomerId").HasColumnType("integer");
            b.Property<DateOnly>("EndDate").HasColumnType("date");
            b.Property<DateOnly>("StartDate").HasColumnType("date");
            b.Property<string>("Status").IsRequired().HasMaxLength(32).HasColumnType("character varying(32)");
            b.HasKey("Id");
            b.HasIndex("ContractNo").IsUnique();
            b.HasIndex("CustomerId");
            b.ToTable("Contracts");
        });

        modelBuilder.Entity("QTKD.Api.Models.PriceList", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
            b.Property<DateOnly>("EffectiveDate").HasColumnType("date");
            b.Property<string>("Name").IsRequired().HasMaxLength(200).HasColumnType("character varying(200)");
            b.HasKey("Id");
            b.ToTable("PriceLists");
        });

        modelBuilder.Entity("QTKD.Api.Models.PriceItem", b =>
        {
            b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("integer");
            NpgsqlPropertyBuilderExtensions.UseIdentityByDefaultColumn(b.Property<int>("Id"));
            b.Property<int>("PriceListId").HasColumnType("integer");
            b.Property<string>("ServiceCode").IsRequired().HasMaxLength(50).HasColumnType("character varying(50)");
            b.Property<decimal>("UnitPrice").HasPrecision(18, 2).HasColumnType("numeric(18,2)");
            b.HasKey("Id");
            b.HasIndex("PriceListId", "ServiceCode").IsUnique();
            b.ToTable("PriceItems");
        });

        modelBuilder.Entity("QTKD.Api.Models.Contract", b =>
        {
            b.HasOne("QTKD.Api.Models.Customer", "Customer")
                .WithMany().HasForeignKey("CustomerId")
                .OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("Customer");
        });

        modelBuilder.Entity("QTKD.Api.Models.PriceItem", b =>
        {
            b.HasOne("QTKD.Api.Models.PriceList", "PriceList")
                .WithMany().HasForeignKey("PriceListId")
                .OnDelete(DeleteBehavior.Restrict).IsRequired();
            b.Navigation("PriceList");
        });
    }
}
