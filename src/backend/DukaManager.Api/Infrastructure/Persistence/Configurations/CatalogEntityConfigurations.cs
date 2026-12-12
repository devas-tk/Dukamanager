using DukaManager.Api.Domain.Businesses;
using DukaManager.Api.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DukaManager.Api.Infrastructure.Persistence.Configurations;

internal sealed class BusinessConfiguration : IEntityTypeConfiguration<Business>
{
    public void Configure(EntityTypeBuilder<Business> builder)
    {
        builder.ToTable("businesses", table =>
            table.HasCheckConstraint("ck_businesses_status", "\"status\" IN ('active','suspended','closed')"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.LegalName).HasColumnName("legal_name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.DisplayName).HasColumnName("display_name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.CurrencyCode).HasColumnName("currency_code").HasColumnType("char(3)").IsRequired();
        builder.Property(x => x.TimeZone).HasColumnName("time_zone").HasMaxLength(64).IsRequired();
        builder.Property(x => x.Status).HasColumnName("status").HasColumnType("text").IsRequired();
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamptz");
        builder.HasIndex(x => x.Status).HasDatabaseName("ix_businesses_status");
    }
}

internal sealed class ShopLocationConfiguration : IEntityTypeConfiguration<ShopLocation>
{
    public void Configure(EntityTypeBuilder<ShopLocation> builder)
    {
        builder.ToTable("shop_locations", table =>
            table.HasCheckConstraint("ck_shop_locations_name_nonempty", "length(btrim(name)) > 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.BusinessId).HasColumnName("business_id").IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(160).IsRequired();
        builder.Property(x => x.AddressText).HasColumnName("address_text").HasMaxLength(500);
        builder.Property(x => x.Phone).HasColumnName("phone").HasMaxLength(32);
        builder.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamptz");
        builder.HasOne<Business>().WithMany().HasForeignKey(x => x.BusinessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasAlternateKey(x => new { x.BusinessId, x.Id }).HasName("ak_shop_locations_business_id_id");
        builder.HasIndex(x => new { x.BusinessId, x.Name }).IsUnique()
            .HasDatabaseName("ux_shop_locations_business_name");
        builder.HasIndex(x => new { x.BusinessId, x.IsActive }).HasDatabaseName("ix_shop_locations_business_active");
    }
}

internal sealed class UnitOfMeasureConfiguration : IEntityTypeConfiguration<UnitOfMeasure>
{
    public void Configure(EntityTypeBuilder<UnitOfMeasure> builder)
    {
        builder.ToTable("units_of_measure", table =>
            table.HasCheckConstraint("ck_units_of_measure_code_nonempty", "length(btrim(code)) > 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.Code).HasColumnName("code").HasMaxLength(24).IsRequired();
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
        builder.Property(x => x.Dimension).HasColumnName("dimension").HasMaxLength(32).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.HasIndex(x => x.Code).IsUnique().HasDatabaseName("ux_units_of_measure_code");
    }
}

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("categories", table =>
            table.HasCheckConstraint("ck_categories_name_nonempty", "length(btrim(name)) > 0"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.BusinessId).HasColumnName("business_id").IsRequired();
        builder.Property(x => x.ParentCategoryId).HasColumnName("parent_category_id");
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
        builder.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamptz");
        builder.HasAlternateKey(x => new { x.BusinessId, x.Id }).HasName("ak_categories_business_id_id");
        builder.HasOne<Business>().WithMany().HasForeignKey(x => x.BusinessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Category>().WithMany().HasForeignKey(x => new { x.BusinessId, x.ParentCategoryId })
            .HasPrincipalKey(x => new { x.BusinessId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.BusinessId, x.Name }).IsUnique()
            .HasFilter("\"parent_category_id\" IS NULL")
            .HasDatabaseName("ux_categories_business_root_name");
        builder.HasIndex(x => new { x.BusinessId, x.ParentCategoryId, x.Name }).IsUnique()
            .HasFilter("\"parent_category_id\" IS NOT NULL")
            .HasDatabaseName("ux_categories_business_parent_name");
        builder.HasIndex(x => new { x.BusinessId, x.IsActive }).HasDatabaseName("ix_categories_business_active");
    }
}

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products", table =>
        {
            table.HasCheckConstraint("ck_products_reorder_level_nonnegative", "\"reorder_level\" >= 0");
            table.HasCheckConstraint("ck_products_expiry_requires_batch", "NOT \"track_expiry\" OR \"track_batch\"");
            table.HasCheckConstraint("ck_products_sku_nonempty", "length(btrim(sku)) > 0");
            table.HasCheckConstraint("ck_products_name_nonempty", "length(btrim(name)) > 0");
        });
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(x => x.BusinessId).HasColumnName("business_id").IsRequired();
        builder.Property(x => x.CategoryId).HasColumnName("category_id");
        builder.Property(x => x.Sku).HasColumnName("sku").HasMaxLength(80).IsRequired();
        builder.Property(x => x.Barcode).HasColumnName("barcode").HasMaxLength(128);
        builder.Property(x => x.Name).HasColumnName("name").HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasColumnName("description").HasColumnType("text");
        builder.Property(x => x.BaseUnitId).HasColumnName("base_unit_id").IsRequired();
        builder.Property(x => x.ReorderLevel).HasColumnName("reorder_level").HasPrecision(19, 4);
        builder.Property(x => x.TrackBatch).HasColumnName("track_batch").HasDefaultValue(false);
        builder.Property(x => x.TrackExpiry).HasColumnName("track_expiry").HasDefaultValue(false);
        builder.Property(x => x.IsActive).HasColumnName("is_active").HasDefaultValue(true);
        builder.Property(x => x.RowVersion).HasColumnName("row_version").IsConcurrencyToken().HasDefaultValue(1L);
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamptz");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasColumnType("timestamptz");
        builder.HasAlternateKey(x => new { x.BusinessId, x.Id }).HasName("ak_products_business_id_id");
        builder.HasOne<Business>().WithMany().HasForeignKey(x => x.BusinessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Category>().WithMany().HasForeignKey(x => new { x.BusinessId, x.CategoryId })
            .HasPrincipalKey(x => new { x.BusinessId, x.Id }).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<UnitOfMeasure>().WithMany().HasForeignKey(x => x.BaseUnitId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.BusinessId, x.Sku }).IsUnique().HasDatabaseName("ux_products_business_sku");
        builder.HasIndex(x => new { x.BusinessId, x.Barcode }).IsUnique()
            .HasFilter("\"barcode\" IS NOT NULL AND \"barcode\" <> ''")
            .HasDatabaseName("ux_products_business_barcode");
        builder.HasIndex(x => new { x.BusinessId, x.Name }).HasDatabaseName("ix_products_business_name");
        builder.HasIndex(x => new { x.BusinessId, x.CategoryId, x.IsActive }).HasDatabaseName("ix_products_business_category_active");
    }
}
