using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Extensions.Configuration;

namespace Main1
{
    public partial class SSP_DB_SOIContext : DbContext
    {
        public SSP_DB_SOIContext()
        {
        }

        public SSP_DB_SOIContext(DbContextOptions<SSP_DB_SOIContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Attendance> Attendance { get; set; }
        public virtual DbSet<Block> Block { get; set; }
        public virtual DbSet<Comment> Comment { get; set; }
        public virtual DbSet<ConferenceGroup> ConferenceGroup { get; set; }
        public virtual DbSet<ConferenceGroupMember> ConferenceGroupMember { get; set; }
        public virtual DbSet<ConferenceRoom> ConferenceRoom { get; set; }
        public virtual DbSet<ConferenceRoomMember> ConferenceRoomMember { get; set; }
        public virtual DbSet<Culture> Culture { get; set; }
        public virtual DbSet<Dept> Dept { get; set; }
        public virtual DbSet<Dictionary> Dictionary { get; set; }
        public virtual DbSet<DictionaryItem> DictionaryItem { get; set; }
        public virtual DbSet<Error> Error { get; set; }
        public virtual DbSet<Field> Field { get; set; }
        public virtual DbSet<FieldGroup> FieldGroup { get; set; }
        public virtual DbSet<FieldType> FieldType { get; set; }
        public virtual DbSet<FieldValueAudio> FieldValueAudio { get; set; }
        public virtual DbSet<FieldValueBoolean> FieldValueBoolean { get; set; }
        public virtual DbSet<FieldValueCurrency> FieldValueCurrency { get; set; }
        public virtual DbSet<FieldValueDate> FieldValueDate { get; set; }
        public virtual DbSet<FieldValueDictionary> FieldValueDictionary { get; set; }
        public virtual DbSet<FieldValueFile> FieldValueFile { get; set; }
        public virtual DbSet<FieldValueFloat> FieldValueFloat { get; set; }
        public virtual DbSet<FieldValueFormattedText> FieldValueFormattedText { get; set; }
        public virtual DbSet<FieldValueGeography> FieldValueGeography { get; set; }
        public virtual DbSet<FieldValueImage> FieldValueImage { get; set; }
        public virtual DbSet<FieldValueInteger> FieldValueInteger { get; set; }
        public virtual DbSet<FieldValueLink> FieldValueLink { get; set; }
        public virtual DbSet<FieldValuePairLink> FieldValuePairLink { get; set; }
        public virtual DbSet<FieldValueString> FieldValueString { get; set; }
        public virtual DbSet<FieldValueText> FieldValueText { get; set; }
        public virtual DbSet<FieldValueVideo> FieldValueVideo { get; set; }
        public virtual DbSet<Group> Group { get; set; }
        public virtual DbSet<GroupObjectData> GroupObjectData { get; set; }
        public virtual DbSet<GroupObjectDataSource> GroupObjectDataSource { get; set; }
        public virtual DbSet<GroupObjectType> GroupObjectType { get; set; }
        public virtual DbSet<GroupPermission> GroupPermission { get; set; }
        public virtual DbSet<GroupSection> GroupSection { get; set; }
        public virtual DbSet<GroupSectionGroup> GroupSectionGroup { get; set; }
        public virtual DbSet<GroupStatus> GroupStatus { get; set; }
        public virtual DbSet<GroupUser> GroupUser { get; set; }
        public virtual DbSet<LinkedTask> LinkedTask { get; set; }
        public virtual DbSet<Lock> Lock { get; set; }
        public virtual DbSet<Log> Log { get; set; }
        public virtual DbSet<LogError> LogError { get; set; }
        public virtual DbSet<MapField> MapField { get; set; }
        public virtual DbSet<MapObjectType> MapObjectType { get; set; }
        public virtual DbSet<Menu> Menu { get; set; }
        public virtual DbSet<NextTaskStatus> NextTaskStatus { get; set; }
        public virtual DbSet<ObjectData> ObjectData { get; set; }
        public virtual DbSet<ObjectDataHashKey> ObjectDataHashKey { get; set; }
        public virtual DbSet<ObjectDataRevision> ObjectDataRevision { get; set; }
        public virtual DbSet<ObjectDataSource> ObjectDataSource { get; set; }
        public virtual DbSet<ObjectDataStatusChange> ObjectDataStatusChange { get; set; }
        public virtual DbSet<ObjectDataTag> ObjectDataTag { get; set; }
        public virtual DbSet<ObjectType> ObjectType { get; set; }
        public virtual DbSet<Param> Param { get; set; }
        public virtual DbSet<Permission> Permission { get; set; }
        public virtual DbSet<Plan> Plan { get; set; }
        public virtual DbSet<Report> Report { get; set; }
        public virtual DbSet<ReportCalculatedField> ReportCalculatedField { get; set; }
        public virtual DbSet<ReportCalculatedFunctionType> ReportCalculatedFunctionType { get; set; }
        public virtual DbSet<ReportCellFormat> ReportCellFormat { get; set; }
        public virtual DbSet<ReportCellFormatToType> ReportCellFormatToType { get; set; }
        public virtual DbSet<ReportFileStorage> ReportFileStorage { get; set; }
        public virtual DbSet<ReportFilter> ReportFilter { get; set; }
        public virtual DbSet<ReportFilterOperation> ReportFilterOperation { get; set; }
        public virtual DbSet<ReportFilterOperationToType> ReportFilterOperationToType { get; set; }
        public virtual DbSet<ReportHeader> ReportHeader { get; set; }
        public virtual DbSet<ReportHeaderType> ReportHeaderType { get; set; }
        public virtual DbSet<ReportSort> ReportSort { get; set; }
        public virtual DbSet<ReportSubtotalStyle> ReportSubtotalStyle { get; set; }
        public virtual DbSet<SearchHistory> SearchHistory { get; set; }
        public virtual DbSet<SearchHistoryFieldValue> SearchHistoryFieldValue { get; set; }
        public virtual DbSet<SearchHistoryIdValue> SearchHistoryIdValue { get; set; }
        public virtual DbSet<SearchHistoryObjectType> SearchHistoryObjectType { get; set; }
        public virtual DbSet<Section> Section { get; set; }
        public virtual DbSet<SectionGroup> SectionGroup { get; set; }
        public virtual DbSet<Status> Status { get; set; }
        public virtual DbSet<Tag> Tag { get; set; }
        public virtual DbSet<Task> Task { get; set; }
        public virtual DbSet<TaskComment> TaskComment { get; set; }
        public virtual DbSet<TaskFile> TaskFile { get; set; }
        public virtual DbSet<TaskPerformer> TaskPerformer { get; set; }
        public virtual DbSet<TaskResponsible> TaskResponsible { get; set; }
        public virtual DbSet<TaskStatus> TaskStatus { get; set; }
        public virtual DbSet<TaskWatcher> TaskWatcher { get; set; }
        public virtual DbSet<TempTransferId> TempTransferId { get; set; }
        public virtual DbSet<TermsOfUse> TermsOfUse { get; set; }
        public virtual DbSet<TranslateConstructor> TranslateConstructor { get; set; }
        public virtual DbSet<TranslateData> TranslateData { get; set; }
        public virtual DbSet<TranslateDictionary> TranslateDictionary { get; set; }
        public virtual DbSet<TranslateDictionaryItem> TranslateDictionaryItem { get; set; }
        public virtual DbSet<TranslateField> TranslateField { get; set; }
        public virtual DbSet<TranslateFieldGroup> TranslateFieldGroup { get; set; }
        public virtual DbSet<TranslateFieldType> TranslateFieldType { get; set; }
        public virtual DbSet<TranslateFieldValueFormattedText> TranslateFieldValueFormattedText { get; set; }
        public virtual DbSet<TranslateFieldValueString> TranslateFieldValueString { get; set; }
        public virtual DbSet<TranslateFieldValueText> TranslateFieldValueText { get; set; }
        public virtual DbSet<TranslateHelp> TranslateHelp { get; set; }
        public virtual DbSet<TranslateMobileApp> TranslateMobileApp { get; set; }
        public virtual DbSet<TranslateObjectData> TranslateObjectData { get; set; }
        public virtual DbSet<TranslateObjectType> TranslateObjectType { get; set; }
        public virtual DbSet<TranslateSection> TranslateSection { get; set; }
        public virtual DbSet<TranslateSectionGroup> TranslateSectionGroup { get; set; }
        public virtual DbSet<TranslateSource> TranslateSource { get; set; }
        public virtual DbSet<TranslateTag> TranslateTag { get; set; }
        public virtual DbSet<Translating> Translating { get; set; }
        public virtual DbSet<User> User { get; set; }
        public virtual DbSet<UserBlock> UserBlock { get; set; }
        public virtual DbSet<UserLink> UserLink { get; set; }
        public virtual DbSet<UserLogin> UserLogin { get; set; }
        public virtual DbSet<UserOptions> UserOptions { get; set; }
        public virtual DbSet<UserToken> UserToken { get; set; }

        // Unable to generate entity type for table 'dbo.SpatialTable'. Please see the warning messages.

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();
                optionsBuilder.UseLazyLoadingProxies().UseSqlServer(configuration.GetConnectionString("SSP_DB"));
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Attendance>(entity =>
            {
                entity.Property(e => e.Date).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Ip)
                    .IsRequired()
                    .HasColumnName("IP")
                    .HasMaxLength(15)
                    .HasDefaultValueSql("('0.0.0.0')");

                entity.Property(e => e.UserAgent)
                    .IsRequired()
                    .HasDefaultValueSql("('')");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.Attendance)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_Attendance_ObjectData");

                entity.HasOne(d => d.ObjectType)
                    .WithMany(p => p.Attendance)
                    .HasForeignKey(d => d.ObjectTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Attendance_ObjectType");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Attendance)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Attendance_User");
            });

            modelBuilder.Entity<Block>(entity =>
            {
                entity.Property(e => e.Class)
                    .IsRequired()
                    .HasMaxLength(250)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.Method)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.Region).HasMaxLength(25);

                entity.Property(e => e.Show)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Title).IsRequired();
            });

            modelBuilder.Entity<Comment>(entity =>
            {
                entity.Property(e => e.Created)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.Comment)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_Comment_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.Comment)
                    .HasForeignKey(d => d.ObjectDataId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Comment_ObjectData");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Comment)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_Comment_User");
            });

            modelBuilder.Entity<ConferenceGroup>(entity =>
            {
                entity.Property(e => e.Created).HasColumnType("datetime");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Creator)
                    .WithMany(p => p.ConferenceGroup)
                    .HasForeignKey(d => d.CreatorId)
                    .HasConstraintName("FK_ConferenceGroup_User");
            });

            modelBuilder.Entity<ConferenceGroupMember>(entity =>
            {
                entity.HasKey(e => new { e.ConferenceGroupId, e.UserId });

                entity.HasOne(d => d.ConferenceGroup)
                    .WithMany(p => p.ConferenceGroupMember)
                    .HasForeignKey(d => d.ConferenceGroupId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ConferenceGroupMember_ConferenceGroup");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.ConferenceGroupMember)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_ConferenceGroupMember_User");
            });

            modelBuilder.Entity<ConferenceRoom>(entity =>
            {
                entity.Property(e => e.Completed).HasColumnType("datetime");

                entity.Property(e => e.Created).HasColumnType("datetime");

                entity.Property(e => e.Started).HasColumnType("datetime");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.Creator)
                    .WithMany(p => p.ConferenceRoom)
                    .HasForeignKey(d => d.CreatorId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_ConferenceRoom_User");
            });

            modelBuilder.Entity<ConferenceRoomMember>(entity =>
            {
                entity.HasKey(e => new { e.ConferenceRoomId, e.UserId });

                entity.HasOne(d => d.ConferenceRoom)
                    .WithMany(p => p.ConferenceRoomMember)
                    .HasForeignKey(d => d.ConferenceRoomId)
                    .HasConstraintName("FK_ConferenceRoomMember_Room");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.ConferenceRoomMember)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_ConferenceRoomMember_User");
            });

            modelBuilder.Entity<Culture>(entity =>
            {
                entity.HasIndex(e => e.Description)
                    .HasName("IX_Culture")
                    .IsUnique();

                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(e => e.Icon).HasMaxLength(256);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<Dept>(entity =>
            {
                entity.HasIndex(e => e.SeniorDeptId)
                    .HasName("IX_FK_SeniorDept");

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Dictionary>(entity =>
            {
                entity.HasIndex(e => e.Title)
                    .HasName("UK_Dictionary_Title")
                    .IsUnique();

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.DescriptionEn)
                    .HasColumnName("Description_En")
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.TitleEn)
                    .HasColumnName("Title_En")
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<DictionaryItem>(entity =>
            {
                entity.HasIndex(e => new { e.Title, e.DictionaryId })
                    .HasName("UK_DictionaryItem_Title_DictionaryId")
                    .IsUnique();

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Icon).HasMaxLength(250);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Dictionary)
                    .WithMany(p => p.DictionaryItem)
                    .HasForeignKey(d => d.DictionaryId)
                    .HasConstraintName("FK_DictionaryItem_Dictionary");
            });

            modelBuilder.Entity<Error>(entity =>
            {
                entity.HasKey(e => e.Code);

                entity.Property(e => e.Code).ValueGeneratedNever();

                entity.Property(e => e.Details).IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Field>(entity =>
            {
                entity.HasIndex(e => new { e.Title, e.FieldGroupId })
                    .HasName("AK_Field_TitleInGroup")
                    .IsUnique();

                entity.Property(e => e.DefaultValue)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Format)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Icon).HasMaxLength(250);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Dictionary)
                    .WithMany(p => p.Field)
                    .HasForeignKey(d => d.DictionaryId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_Field_Dictionary");

                entity.HasOne(d => d.FieldGroup)
                    .WithMany(p => p.Field)
                    .HasForeignKey(d => d.FieldGroupId)
                    .HasConstraintName("FK_Field_FieldGroup");

                entity.HasOne(d => d.FieldType)
                    .WithMany(p => p.Field)
                    .HasForeignKey(d => d.FieldTypeId)
                    .HasConstraintName("FK_Field_FieldType");

                entity.HasOne(d => d.LinkField)
                    .WithMany(p => p.InverseLinkField)
                    .HasForeignKey(d => d.LinkFieldId)
                    .HasConstraintName("FK_Field_Field");

                entity.HasOne(d => d.Link)
                    .WithMany(p => p.FieldLink)
                    .HasForeignKey(d => d.LinkId)
                    .HasConstraintName("FK_Field_LinkId");

                entity.HasOne(d => d.LinkType)
                    .WithMany(p => p.FieldLinkType)
                    .HasForeignKey(d => d.LinkTypeId)
                    .HasConstraintName("FK_Field_ObjectType");
            });

            modelBuilder.Entity<FieldGroup>(entity =>
            {
                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.ObjectType)
                    .WithMany(p => p.FieldGroup)
                    .HasForeignKey(d => d.ObjectTypeId)
                    .HasConstraintName("FK_FieldGroup_ObjectType");
            });

            modelBuilder.Entity<FieldType>(entity =>
            {
                entity.Property(e => e.ClassName)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Editable)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.HelpText)
                    .HasMaxLength(2500)
                    .IsUnicode(false);

                entity.Property(e => e.SqlType)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<FieldValueAudio>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.ObjectDataId, e.FieldId, e.Weight });

                entity.Property(e => e.ContentType)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Path)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Value)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueAudio)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueAudio_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueAudio)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueAudio_ObjectData");
            });

            modelBuilder.Entity<FieldValueBoolean>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.Value, e.Description, e.FieldValueBooleanId, e.ObjectDataId, e.FieldId, e.Weight })
                    .HasName("IX_FieldValueBoolean_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueBoolean)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueBoolean_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueBoolean)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueBoolean_ObjectData");
            });

            modelBuilder.Entity<FieldValueCurrency>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.Value, e.Description, e.FieldValueCurrencyId, e.ObjectDataId, e.FieldId, e.Weight })
                    .HasName("IX_FieldValueCurrency_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueCurrency)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueCurrency_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueCurrency)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueCurrency_ObjectData");
            });

            modelBuilder.Entity<FieldValueDate>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.Value, e.Description, e.FieldValueDateId, e.ObjectDataId, e.FieldId, e.Weight })
                    .HasName("IX_FieldValueDate_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueDate)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueDate_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueDate)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueDate_ObjectData");
            });

            modelBuilder.Entity<FieldValueDictionary>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.Value, e.Description, e.FieldValueDictionaryId, e.ObjectDataId, e.FieldId, e.Weight })
                    .HasName("IX_FieldValueDictionary_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueDictionary)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueDictionary_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueDictionary)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueDictionary_ObjectData");

                entity.HasOne(d => d.ValueNavigation)
                    .WithMany(p => p.FieldValueDictionary)
                    .HasForeignKey(d => d.Value)
                    .HasConstraintName("FK_FieldValueDictionary_DictionaryItem");
            });

            modelBuilder.Entity<FieldValueFile>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.ObjectDataId, e.FieldId, e.Weight });

                entity.Property(e => e.ContentType)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Path)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Value)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueFile)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueFile_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueFile)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueFile_ObjectData");
            });

            modelBuilder.Entity<FieldValueFloat>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.Value, e.Description, e.FieldValueFloatId, e.ObjectDataId, e.FieldId, e.Weight })
                    .HasName("IX_FieldValueFloat_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueFloat)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueFloat_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueFloat)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueFloat_ObjectData");
            });

            modelBuilder.Entity<FieldValueFormattedText>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.Description, e.FieldValueFormattedTextId, e.ObjectDataId, e.FieldId, e.Weight })
                    .HasName("IX_FieldValueFormattedText_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Value)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueFormattedText)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueFormattedText_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueFormattedText)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueFormattedText_ObjectData");
            });

            modelBuilder.Entity<FieldValueGeography>(entity =>
            {
                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueGeography)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueGeography_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueGeography)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueGeography_ObjectData");
            });

            modelBuilder.Entity<FieldValueImage>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.ObjectDataId, e.FieldId, e.Weight });

                entity.Property(e => e.ContentType)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Path)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Value)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueImage)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueImage_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueImage)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueImage_ObjectData");
            });

            modelBuilder.Entity<FieldValueInteger>(entity =>
            {
                entity.HasIndex(e => e.FieldId)
                    .HasName("FieldIdIndex");

                entity.HasIndex(e => e.ObjectDataId)
                    .HasName("ObjectDataIdIndex");

                entity.HasIndex(e => new { e.Value, e.Description, e.FieldValueIntegerId, e.ObjectDataId, e.FieldId, e.Weight })
                    .HasName("IX_FieldValueInteger_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueInteger)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueInteger_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueInteger)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueInteger_ObjectData");
            });

            modelBuilder.Entity<FieldValueLink>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.Value, e.Description, e.FieldValueLinkId, e.ObjectDataId, e.FieldId, e.Weight })
                    .HasName("IX_FieldValueLink_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueLink)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueLink_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueLink)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueLink_ObjectData");
            });

            modelBuilder.Entity<FieldValuePairLink>(entity =>
            {
                entity.HasIndex(e => new { e.Description, e.FieldValuePairLinkId, e.FirstFieldId, e.SecondFieldId, e.FirstObjectId, e.SecondObjectId, e.Weight })
                    .HasName("IX_FieldValuePairLink_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.FirstField)
                    .WithMany(p => p.FieldValuePairLinkFirstField)
                    .HasForeignKey(d => d.FirstFieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValuePairLink_FirstFieldId");

                entity.HasOne(d => d.FirstObject)
                    .WithMany(p => p.FieldValuePairLinkFirstObject)
                    .HasForeignKey(d => d.FirstObjectId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValuePairLink_FirstObjectId");

                entity.HasOne(d => d.SecondField)
                    .WithMany(p => p.FieldValuePairLinkSecondField)
                    .HasForeignKey(d => d.SecondFieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValuePairLink_SecondFieldId");

                entity.HasOne(d => d.SecondObject)
                    .WithMany(p => p.FieldValuePairLinkSecondObject)
                    .HasForeignKey(d => d.SecondObjectId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValuePairLink_SecondObjectId");
            });

            modelBuilder.Entity<FieldValueString>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.Value, e.Description, e.FieldValueStringId, e.ObjectDataId, e.FieldId, e.Weight })
                    .HasName("IX_FieldValueString_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueString)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueString_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueString)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueString_ObjectData");
            });

            modelBuilder.Entity<FieldValueText>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.Value, e.Description, e.FieldValueTextId, e.ObjectDataId, e.FieldId, e.Weight })
                    .HasName("IX_FieldValueText_ObjectDataId_FieldId_Weight");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasMaxLength(2500)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueText)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueText_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueText)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueText_ObjectData");
            });

            modelBuilder.Entity<FieldValueVideo>(entity =>
            {
                entity.HasIndex(e => e.FieldId);

                entity.HasIndex(e => e.ObjectDataId);

                entity.HasIndex(e => new { e.ObjectDataId, e.FieldId, e.Weight });

                entity.Property(e => e.ContentType)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Path)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Value)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.FieldValueVideo)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_FieldValueVideo_Field");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.FieldValueVideo)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_FieldValueVideo_ObjectData");
            });

            modelBuilder.Entity<Group>(entity =>
            {
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<GroupObjectData>(entity =>
            {
                entity.HasKey(e => new { e.ObjectDataId, e.GroupId });

                entity.HasOne(d => d.Group)
                    .WithMany(p => p.GroupObjectData)
                    .HasForeignKey(d => d.GroupId)
                    .HasConstraintName("FK_GroupObjectData_ToGroup");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.GroupObjectData)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_GroupObjectData_ToObjectData");
            });

            modelBuilder.Entity<GroupObjectDataSource>(entity =>
            {
                entity.HasKey(e => new { e.GroupId, e.ObjectDataSourceId });

                entity.HasOne(d => d.Group)
                    .WithMany(p => p.GroupObjectDataSource)
                    .HasForeignKey(d => d.GroupId)
                    .HasConstraintName("FK_GroupObjectDataSource_Group");

                entity.HasOne(d => d.ObjectDataSource)
                    .WithMany(p => p.GroupObjectDataSource)
                    .HasForeignKey(d => d.ObjectDataSourceId)
                    .HasConstraintName("FK_GroupObjectDataSource_ObjectDataSource");
            });

            modelBuilder.Entity<GroupObjectType>(entity =>
            {
                entity.HasKey(e => new { e.GroupId, e.ObjectTypeId });

                entity.HasOne(d => d.Group)
                    .WithMany(p => p.GroupObjectType)
                    .HasForeignKey(d => d.GroupId)
                    .HasConstraintName("FK_GroupObjectType_Group");

                entity.HasOne(d => d.ObjectType)
                    .WithMany(p => p.GroupObjectType)
                    .HasForeignKey(d => d.ObjectTypeId)
                    .HasConstraintName("FK_GroupObjectType_ObjectType");
            });

            modelBuilder.Entity<GroupPermission>(entity =>
            {
                entity.HasKey(e => new { e.PermissionId, e.GroupId });

                entity.HasOne(d => d.Group)
                    .WithMany(p => p.GroupPermission)
                    .HasForeignKey(d => d.GroupId)
                    .HasConstraintName("FK_GroupPermission_Group");

                entity.HasOne(d => d.Permission)
                    .WithMany(p => p.GroupPermission)
                    .HasForeignKey(d => d.PermissionId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_GroupPermission_Permission");
            });

            modelBuilder.Entity<GroupSection>(entity =>
            {
                entity.HasKey(e => new { e.GroupId, e.SectionId });

                entity.HasOne(d => d.Group)
                    .WithMany(p => p.GroupSection)
                    .HasForeignKey(d => d.GroupId)
                    .HasConstraintName("FK_GroupSection_GroupId");

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.GroupSection)
                    .HasForeignKey(d => d.SectionId)
                    .HasConstraintName("FK_GroupSection_SectionId");
            });

            modelBuilder.Entity<GroupSectionGroup>(entity =>
            {
                entity.HasKey(e => new { e.GroupId, e.SectionGroupId });

                entity.HasOne(d => d.Group)
                    .WithMany(p => p.GroupSectionGroup)
                    .HasForeignKey(d => d.GroupId)
                    .HasConstraintName("FK_GroupSectionGroup_GroupId");

                entity.HasOne(d => d.SectionGroup)
                    .WithMany(p => p.GroupSectionGroup)
                    .HasForeignKey(d => d.SectionGroupId)
                    .HasConstraintName("FK_GroupSectionGroup_SectionGroupId");
            });

            modelBuilder.Entity<GroupStatus>(entity =>
            {
                entity.HasKey(e => new { e.GroupId, e.StatusId });

                entity.HasOne(d => d.Group)
                    .WithMany(p => p.GroupStatus)
                    .HasForeignKey(d => d.GroupId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_GroupStatus_GroupId");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.GroupStatus)
                    .HasForeignKey(d => d.StatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_GroupStatus_StatusId");
            });

            modelBuilder.Entity<GroupUser>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.GroupId });

                entity.HasOne(d => d.Group)
                    .WithMany(p => p.GroupUser)
                    .HasForeignKey(d => d.GroupId)
                    .HasConstraintName("FK_GroupUser_Group");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.GroupUser)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_GroupUser_User");
            });

            modelBuilder.Entity<LinkedTask>(entity =>
            {
                entity.HasKey(e => new { e.MasterTaskId, e.SlaveTaskId });

                entity.HasIndex(e => e.MasterTaskId)
                    .HasName("IX_FK_LinkedTask_MasterTask");

                entity.HasIndex(e => e.SlaveTaskId)
                    .HasName("IX_FK_LinkedTask_SlaveTask");

                entity.HasOne(d => d.MasterTask)
                    .WithMany(p => p.LinkedTask)
                    .HasForeignKey(d => d.MasterTaskId)
                    .HasConstraintName("FK_LinkedTask_MasterTask");
            });

            modelBuilder.Entity<Lock>(entity =>
            {
                entity.HasIndex(e => new { e.ObjectDataId, e.UserId })
                    .HasName("IX_Lock_ObjectDataId");

                entity.Property(e => e.Time)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Lock)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_Lock_UserId");
            });

            modelBuilder.Entity<Log>(entity =>
            {
                entity.HasIndex(e => new { e.Created, e.UserId });

                entity.Property(e => e.Action)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Message)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.ObjectTitle).IsUnicode(false);

                entity.Property(e => e.Type)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.UserName)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.Log)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_Log_UserId");
            });

            modelBuilder.Entity<LogError>(entity =>
            {
                entity.HasIndex(e => new { e.Created, e.UserId })
                    .HasName("de");

                entity.Property(e => e.ExceptionMessage)
                    .IsRequired()
                    .IsUnicode(false);

                entity.Property(e => e.Message)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.ObjectTitle)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Type)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.UserName)
                    .HasMaxLength(255)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<MapField>(entity =>
            {
                entity.Property(e => e.ImpFieldTitle)
                    .HasMaxLength(1000)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.ImpObjectTypeHash)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.HasOne(d => d.MapObjectType)
                    .WithMany(p => p.MapField)
                    .HasForeignKey(d => d.MapObjectTypeId)
                    .HasConstraintName("FK_MapField_MapObjectType");
            });

            modelBuilder.Entity<MapObjectType>(entity =>
            {
                entity.Property(e => e.ImpObjectTypeHash)
                    .IsRequired()
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.NeedMap)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.ObjectType)
                    .WithMany(p => p.MapObjectType)
                    .HasForeignKey(d => d.ObjectTypeId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_MapObjectType_ObjectType");
            });

            modelBuilder.Entity<Menu>(entity =>
            {
                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Url)
                    .IsRequired()
                    .IsUnicode(false);
            });

            modelBuilder.Entity<NextTaskStatus>(entity =>
            {
                entity.HasKey(e => new { e.TaskStatusId, e.NextTaskStatusId });

                entity.HasOne(d => d.NextTaskStatusNavigation)
                    .WithMany(p => p.NextTaskStatusNextTaskStatusNavigation)
                    .HasForeignKey(d => d.NextTaskStatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_NextTaskStatus_NextTaskStatusId");

                entity.HasOne(d => d.TaskStatus)
                    .WithMany(p => p.NextTaskStatusTaskStatus)
                    .HasForeignKey(d => d.TaskStatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_NextTaskStatus_TaskStatusId");
            });

            modelBuilder.Entity<ObjectData>(entity =>
            {
                entity.HasIndex(e => e.ObjectTypeId);

                entity.HasIndex(e => e.SectionId);

                entity.HasIndex(e => e.UserId);

                entity.HasIndex(e => new { e.ObjectDataId, e.ObjectTypeId, e.SectionId, e.UserId, e.ObjectDataSourceId, e.StatusId, e.Created, e.Title })
                    .HasName("IX_ObjectData_Created_Title");

                entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.StatusId).HasDefaultValueSql("((1))");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Updated).HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.ObjectDataSource)
                    .WithMany(p => p.ObjectData)
                    .HasForeignKey(d => d.ObjectDataSourceId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_ObjectData_ObjectDataSource");

                entity.HasOne(d => d.ObjectType)
                    .WithMany(p => p.ObjectData)
                    .HasForeignKey(d => d.ObjectTypeId)
                    .HasConstraintName("FK_ObjectData_ObjectType");

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.ObjectData)
                    .HasForeignKey(d => d.SectionId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ObjectData_Section");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.ObjectData)
                    .HasForeignKey(d => d.StatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ObjectData_Status");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.ObjectData)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ObjectData_User");
            });

            modelBuilder.Entity<ObjectDataHashKey>(entity =>
            {
                entity.HasKey(e => e.ObjectDataId);

                entity.Property(e => e.ObjectDataId).ValueGeneratedNever();

                entity.Property(e => e.HashKey)
                    .IsRequired()
                    .HasMaxLength(1000);

                entity.HasOne(d => d.ObjectData)
                    .WithOne(p => p.ObjectDataHashKey)
                    .HasForeignKey<ObjectDataHashKey>(d => d.ObjectDataId)
                    .HasConstraintName("FK_ObjectDataHashKey_ObjectData");
            });

            modelBuilder.Entity<ObjectDataRevision>(entity =>
            {
                entity.HasIndex(e => e.ObjectDataId);

                entity.Property(e => e.Content).IsUnicode(false);

                entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.PlainContent).IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.ObjectDataRevision)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_ObjectDataRevision_ObjectData");
            });

            modelBuilder.Entity<ObjectDataSource>(entity =>
            {
                entity.Property(e => e.Country)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.InformationLevel)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Location)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ShortTitle)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Site)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ObjectDataStatusChange>(entity =>
            {
                entity.HasIndex(e => new { e.ObjectDataStatusChangeId, e.Updated, e.ObjectDataId, e.StatusId, e.UserId })
                    .HasName("IX_ObjectDataStatusChange_Created_Title");

                entity.Property(e => e.Updated).HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.ObjectDataStatusChange)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_ObjectDataStatusChange_ObjectData");

                entity.HasOne(d => d.Status)
                    .WithMany(p => p.ObjectDataStatusChange)
                    .HasForeignKey(d => d.StatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ObjectDataStatusChange_Status");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.ObjectDataStatusChange)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ObjectDataStatusChange_User");
            });

            modelBuilder.Entity<ObjectDataTag>(entity =>
            {
                entity.HasKey(e => new { e.ObjectDataId, e.TagId });

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.ObjectDataTag)
                    .HasForeignKey(d => d.ObjectDataId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ObjectDataTag_ObjectData");

                entity.HasOne(d => d.Tag)
                    .WithMany(p => p.ObjectDataTag)
                    .HasForeignKey(d => d.TagId)
                    .HasConstraintName("FK_ObjectDataTag_Tag");
            });

            modelBuilder.Entity<ObjectType>(entity =>
            {
                entity.Property(e => e.Color)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.DisplayTitle)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Icon)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.IconMobile)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.CreateU)
                    .WithMany(p => p.ObjectTypeCreateU)
                    .HasForeignKey(d => d.CreateUid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ObjectType_User_created");

                entity.HasOne(d => d.UpdateU)
                    .WithMany(p => p.ObjectTypeUpdateU)
                    .HasForeignKey(d => d.UpdateUid)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ObjectType_User_updated");
            });

            modelBuilder.Entity<Param>(entity =>
            {
                entity.HasKey(e => e.Key);

                entity.Property(e => e.Key)
                    .HasMaxLength(10)
                    .ValueGeneratedNever();
            });

            modelBuilder.Entity<Permission>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.Permission1)
                    .IsRequired()
                    .HasColumnName("Permission")
                    .HasMaxLength(50);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<Plan>(entity =>
            {
                entity.HasIndex(e => e.AuthorId)
                    .HasName("IX_FK_PlanUser");

                entity.HasIndex(e => e.Created)
                    .HasName("IX_FK_Created");

                entity.HasIndex(e => e.DeptId)
                    .HasName("IX_FK_DeptPlan");

                entity.HasIndex(e => e.EndDate)
                    .HasName("IX_FK_EndData");

                entity.HasIndex(e => e.StartDate)
                    .HasName("IX_FK_BeginData");

                entity.Property(e => e.Comment).IsUnicode(false);

                entity.Property(e => e.Created).HasColumnType("datetime");

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.EndDate).HasColumnType("datetime");

                entity.Property(e => e.Initiator)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Removed).HasColumnType("datetime");

                entity.Property(e => e.StartDate).HasColumnType("datetime");

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Author)
                    .WithMany(p => p.Plan)
                    .HasForeignKey(d => d.AuthorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_PlanUser");

                entity.HasOne(d => d.Dept)
                    .WithMany(p => p.Plan)
                    .HasForeignKey(d => d.DeptId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_DeptPlan");
            });

            modelBuilder.Entity<Report>(entity =>
            {
                entity.Property(e => e.Description)
                    .HasMaxLength(1000)
                    .IsUnicode(false);

                entity.Property(e => e.FileTemplate)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.ObjectType)
                    .WithMany(p => p.Report)
                    .HasForeignKey(d => d.ObjectTypeId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_Report_ObjectType");
            });

            modelBuilder.Entity<ReportCalculatedField>(entity =>
            {
                entity.HasOne(d => d.ReportHeaderMaster)
                    .WithMany(p => p.ReportCalculatedFieldReportHeaderMaster)
                    .HasForeignKey(d => d.ReportHeaderMasterId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ReportCalculatedField_ReportHeaderMaster");

                entity.HasOne(d => d.ReportHeaderSlave)
                    .WithMany(p => p.ReportCalculatedFieldReportHeaderSlave)
                    .HasForeignKey(d => d.ReportHeaderSlaveId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_ReportCalculatedField_ReportHeaderSlave");
            });

            modelBuilder.Entity<ReportCalculatedFunctionType>(entity =>
            {
                entity.HasKey(e => e.ReportHeaderFunctionTypeId);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<ReportCellFormat>(entity =>
            {
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<ReportCellFormatToType>(entity =>
            {
                entity.Property(e => e.Id).HasColumnName("id");

                entity.HasOne(d => d.FieldType)
                    .WithMany(p => p.ReportCellFormatToType)
                    .HasForeignKey(d => d.FieldTypeId)
                    .HasConstraintName("FK_ReportCellFormatToType_FieldType");

                entity.HasOne(d => d.ReportCellFormat)
                    .WithMany(p => p.ReportCellFormatToType)
                    .HasForeignKey(d => d.ReportCellFormatId)
                    .HasConstraintName("FK_ReportCellFormatToType_ReportCellFormat");
            });

            modelBuilder.Entity<ReportFileStorage>(entity =>
            {
                entity.Property(e => e.Description).HasMaxLength(1000);

                entity.Property(e => e.ReportFileName).HasDefaultValueSql("(newid())");

                entity.Property(e => e.TimeCreate)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.Report)
                    .WithMany(p => p.ReportFileStorage)
                    .HasForeignKey(d => d.ReportId)
                    .HasConstraintName("FK_ReportFileStorage_Report");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.ReportFileStorage)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_ReportFileStorage_User");
            });

            modelBuilder.Entity<ReportFilter>(entity =>
            {
                entity.Property(e => e.Description).HasMaxLength(250);

                entity.Property(e => e.Title).HasMaxLength(250);

                entity.Property(e => e.Value).HasMaxLength(512);

                entity.HasOne(d => d.ObjectDataField)
                    .WithMany(p => p.ReportFilter)
                    .HasForeignKey(d => d.ObjectDataFieldId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ReportFilter_ObjectDataField");

                entity.HasOne(d => d.Operation)
                    .WithMany(p => p.ReportFilter)
                    .HasForeignKey(d => d.OperationId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ReportFilter_ReportFilterOperation");

                entity.HasOne(d => d.Report)
                    .WithMany(p => p.ReportFilter)
                    .HasForeignKey(d => d.ReportId)
                    .HasConstraintName("FK_ReportFilter_Report");
            });

            modelBuilder.Entity<ReportFilterOperation>(entity =>
            {
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<ReportFilterOperationToType>(entity =>
            {
                entity.HasOne(d => d.FieldType)
                    .WithMany(p => p.ReportFilterOperationToType)
                    .HasForeignKey(d => d.FieldTypeId)
                    .HasConstraintName("FK_ReportFilterOperationToType_FieldType");

                entity.HasOne(d => d.ReportFilterOperation)
                    .WithMany(p => p.ReportFilterOperationToType)
                    .HasForeignKey(d => d.ReportFilterOperationId)
                    .HasConstraintName("FK_ReportFilterOperationToType_ReportFilterOperation");
            });

            modelBuilder.Entity<ReportHeader>(entity =>
            {
                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.CalculatedFunction)
                    .WithMany(p => p.ReportHeader)
                    .HasForeignKey(d => d.CalculatedFunctionId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ReportHeader_FunctionType ");

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.ReportHeader)
                    .HasForeignKey(d => d.FieldId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ReportHeader_Field");

                entity.HasOne(d => d.ReportCellFormat)
                    .WithMany(p => p.ReportHeader)
                    .HasForeignKey(d => d.ReportCellFormatId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_ReportHeader_ReportCellFormat");

                entity.HasOne(d => d.ReportHeaderType)
                    .WithMany(p => p.ReportHeader)
                    .HasForeignKey(d => d.ReportHeaderTypeId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_ReportHeader_ReportHeaderType ");

                entity.HasOne(d => d.Report)
                    .WithMany(p => p.ReportHeader)
                    .HasForeignKey(d => d.ReportId)
                    .HasConstraintName("FK_ReportHeader_Report ");
            });

            modelBuilder.Entity<ReportHeaderType>(entity =>
            {
                entity.Property(e => e.Description).HasMaxLength(100);

                entity.Property(e => e.Title).HasMaxLength(50);
            });

            modelBuilder.Entity<ReportSort>(entity =>
            {
                entity.Property(e => e.IsUp)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.SubtotalMask)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.HasOne(d => d.Report)
                    .WithMany(p => p.ReportSort)
                    .HasForeignKey(d => d.ReportId)
                    .HasConstraintName("FK_ReportSort_Report");
            });

            modelBuilder.Entity<ReportSubtotalStyle>(entity =>
            {
                entity.HasKey(e => e.RteportSubtotalStyleId);

                entity.Property(e => e.BakgroundColor)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Border).HasMaxLength(250);

                entity.Property(e => e.StyleName)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.StyleText).HasMaxLength(50);

                entity.HasOne(d => d.Report)
                    .WithMany(p => p.ReportSubtotalStyle)
                    .HasForeignKey(d => d.ReportId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_RteportSubtotalFormat_Report");
            });

            modelBuilder.Entity<SearchHistory>(entity =>
            {
                entity.Property(e => e.Date).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.JsonConditions).IsUnicode(false);

                entity.Property(e => e.Query)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.SearchHistory)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_SearchHistory_UserId");
            });

            modelBuilder.Entity<SearchHistoryFieldValue>(entity =>
            {
                entity.Property(e => e.BoolOperation)
                    .HasMaxLength(5)
                    .IsUnicode(false);

                entity.Property(e => e.Condition)
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.FieldClassName)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.FieldTitle)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.FormattedTextValue)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.StringValue)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.TextValue)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.SearchHistory)
                    .WithMany(p => p.SearchHistoryFieldValue)
                    .HasForeignKey(d => d.SearchHistoryId)
                    .HasConstraintName("FK_SearchHistoryFieldValue_SearchHistory");
            });

            modelBuilder.Entity<SearchHistoryIdValue>(entity =>
            {
                entity.Property(e => e.Title)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.SearchHistoryFieldValue)
                    .WithMany(p => p.SearchHistoryIdValue)
                    .HasForeignKey(d => d.SearchHistoryFieldValueId)
                    .HasConstraintName("FK_SearchHistoryIdValue_SearchHistoryFieldValue");
            });

            modelBuilder.Entity<SearchHistoryObjectType>(entity =>
            {
                entity.Property(e => e.Title)
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.SearchHistory)
                    .WithMany(p => p.SearchHistoryObjectType)
                    .HasForeignKey(d => d.SearchHistoryId)
                    .HasConstraintName("FK_SearchHistoryObjectType_SearchHistory");
            });

            modelBuilder.Entity<Section>(entity =>
            {
                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Responsible)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasDefaultValueSql("('')");

                entity.Property(e => e.SectionGroupId).HasDefaultValueSql("((1))");

                entity.Property(e => e.ShortTitle)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.SectionGroup)
                    .WithMany(p => p.Section)
                    .HasForeignKey(d => d.SectionGroupId)
                    .HasConstraintName("FK_Section_SectionGroup");
            });

            modelBuilder.Entity<SectionGroup>(entity =>
            {
                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Status>(entity =>
            {
                entity.Property(e => e.Color)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Icon)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Tag>(entity =>
            {
                entity.Property(e => e.TagId).ValueGeneratedNever();

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasMaxLength(200)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Task>(entity =>
            {
                entity.HasIndex(e => e.AuthorId)
                    .HasName("IX_FK_TaskAuthor");

                entity.HasIndex(e => e.PlanId)
                    .HasName("IX_FK_TaskPlan");

                entity.HasIndex(e => e.TaskStatusId)
                    .HasName("IX_FK_TaskStat");

                entity.Property(e => e.AcceptDate).HasColumnType("datetime");

                entity.Property(e => e.Archival).HasColumnType("datetime");

                entity.Property(e => e.Created).HasColumnType("datetime");

                entity.Property(e => e.DeptEndDate).HasColumnType("datetime");

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.HeadEndDate).HasColumnType("datetime");

                entity.Property(e => e.IncomingNumber)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Initiator)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Resolution)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Result)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasDefaultValueSql("(' ')");

                entity.Property(e => e.SubscriptionNumber)
                    .HasMaxLength(100)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);

                entity.HasOne(d => d.Author)
                    .WithMany(p => p.Task)
                    .HasForeignKey(d => d.AuthorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TaskAuthor");

                entity.HasOne(d => d.Plan)
                    .WithMany(p => p.Task)
                    .HasForeignKey(d => d.PlanId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_TaskPlan");

                entity.HasOne(d => d.TaskStatus)
                    .WithMany(p => p.Task)
                    .HasForeignKey(d => d.TaskStatusId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TaskStatus");
            });

            modelBuilder.Entity<TaskComment>(entity =>
            {
                entity.HasIndex(e => e.AuthorId)
                    .HasName("IX_FK_TaskComment_AuthorId");

                entity.HasIndex(e => e.Created)
                    .HasName("IX_FK_TaskComment_Created");

                entity.HasIndex(e => e.TaskId)
                    .HasName("IX_FK_TaskComment_TaskId");

                entity.Property(e => e.Text)
                    .IsRequired()
                    .IsUnicode(false);

                entity.HasOne(d => d.Author)
                    .WithMany(p => p.TaskComment)
                    .HasForeignKey(d => d.AuthorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_CommentAuthor");

                entity.HasOne(d => d.Task)
                    .WithMany(p => p.TaskComment)
                    .HasForeignKey(d => d.TaskId)
                    .HasConstraintName("FK_CommentTask");
            });

            modelBuilder.Entity<TaskFile>(entity =>
            {
                entity.HasKey(e => e.FileId);

                entity.HasIndex(e => e.TaskId)
                    .HasName("IX_FK_TaskFiles");

                entity.Property(e => e.Description).IsUnicode(false);

                entity.Property(e => e.Path)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.Task)
                    .WithMany(p => p.TaskFile)
                    .HasForeignKey(d => d.TaskId)
                    .HasConstraintName("FK_TaskFiles");
            });

            modelBuilder.Entity<TaskPerformer>(entity =>
            {
                entity.HasKey(e => new { e.TaskId, e.UserId });

                entity.HasIndex(e => e.TaskId)
                    .HasName("IX_FK_TaskPerformer_Task");

                entity.HasIndex(e => e.UserId)
                    .HasName("IX_FK_TaskPerformer_User");

                entity.HasOne(d => d.Task)
                    .WithMany(p => p.TaskPerformer)
                    .HasForeignKey(d => d.TaskId)
                    .HasConstraintName("FK_TaskPerformer_Task");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TaskPerformer)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TaskPerformer_User");
            });

            modelBuilder.Entity<TaskResponsible>(entity =>
            {
                entity.HasKey(e => new { e.TaskId, e.UserId });

                entity.HasIndex(e => e.TaskId)
                    .HasName("IX_FK_TaskResponsible_Task");

                entity.HasIndex(e => e.UserId)
                    .HasName("IX_FK_TaskResponsible_User");

                entity.HasOne(d => d.Task)
                    .WithMany(p => p.TaskResponsible)
                    .HasForeignKey(d => d.TaskId)
                    .HasConstraintName("FK_TaskResponsible_Task");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TaskResponsible)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TaskResponsible_User");
            });

            modelBuilder.Entity<TaskStatus>(entity =>
            {
                entity.Property(e => e.Color)
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Icon)
                    .HasMaxLength(25)
                    .IsUnicode(false);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TaskWatcher>(entity =>
            {
                entity.HasKey(e => new { e.TaskId, e.UserId });

                entity.HasIndex(e => e.TaskId)
                    .HasName("IX_FK_TaskWatcher_Task");

                entity.HasIndex(e => e.UserId)
                    .HasName("IX_FK_TaskWatcher_User");

                entity.HasOne(d => d.Task)
                    .WithMany(p => p.TaskWatcher)
                    .HasForeignKey(d => d.TaskId)
                    .HasConstraintName("FK_TaskWatcher_Task");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.TaskWatcher)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TaskWatcher_User");
            });

            modelBuilder.Entity<TempTransferId>(entity =>
            {
                entity.HasKey(e => e.Id)
                    .ForSqlServerIsClustered(false);

                entity.ToTable("Temp_transferId");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.IdNak).HasColumnName("id_nak");

                entity.Property(e => e.IdSsp).HasColumnName("id_ssp");

                entity.Property(e => e.NameNak)
                    .IsRequired()
                    .HasColumnName("name_nak")
                    .HasMaxLength(255);

                entity.Property(e => e.Type)
                    .IsRequired()
                    .HasColumnName("type")
                    .HasMaxLength(50);
            });

            modelBuilder.Entity<TermsOfUse>(entity =>
            {
                entity.HasKey(e => e.Culture);

                entity.Property(e => e.Culture)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .ValueGeneratedNever();

                entity.Property(e => e.Text)
                    .IsRequired()
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TranslateConstructor>(entity =>
            {
                entity.Property(e => e.Culture)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(e => e.Description).HasMaxLength(250);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.HasOne(d => d.CultureNavigation)
                    .WithMany(p => p.TranslateConstructor)
                    .HasPrincipalKey(p => p.Description)
                    .HasForeignKey(d => d.Culture)
                    .HasConstraintName("FK_TranslateConstructor_Culture");
            });

            modelBuilder.Entity<TranslateData>(entity =>
            {
                entity.Property(e => e.Culture)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(500);

                entity.HasOne(d => d.CultureNavigation)
                    .WithMany(p => p.TranslateData)
                    .HasPrincipalKey(p => p.Description)
                    .HasForeignKey(d => d.Culture)
                    .HasConstraintName("FK_TranslateData_Culture");
            });

            modelBuilder.Entity<TranslateDictionary>(entity =>
            {
                entity.HasKey(e => new { e.DictionaryId, e.TranslateConstructorId });

                entity.HasOne(d => d.Dictionary)
                    .WithMany(p => p.TranslateDictionary)
                    .HasForeignKey(d => d.DictionaryId)
                    .HasConstraintName("FK_TranslateDictionary_Dictionary");

                entity.HasOne(d => d.TranslateConstructor)
                    .WithMany(p => p.TranslateDictionary)
                    .HasForeignKey(d => d.TranslateConstructorId)
                    .HasConstraintName("FK_TranslateDictionary_TranslateConstructor");
            });

            modelBuilder.Entity<TranslateDictionaryItem>(entity =>
            {
                entity.HasKey(e => new { e.DictionaryItemId, e.TranslateConstructorId });

                entity.HasOne(d => d.DictionaryItem)
                    .WithMany(p => p.TranslateDictionaryItem)
                    .HasForeignKey(d => d.DictionaryItemId)
                    .HasConstraintName("FK_TranslateDictionaryItem_DictionaryItem");

                entity.HasOne(d => d.TranslateConstructor)
                    .WithMany(p => p.TranslateDictionaryItem)
                    .HasForeignKey(d => d.TranslateConstructorId)
                    .HasConstraintName("FK_TranslateDictionaryItem_TranslateConstructor");
            });

            modelBuilder.Entity<TranslateField>(entity =>
            {
                entity.HasKey(e => new { e.FieldId, e.TranslateConstructorId });

                entity.HasOne(d => d.Field)
                    .WithMany(p => p.TranslateField)
                    .HasForeignKey(d => d.FieldId)
                    .HasConstraintName("FK_TranslateField_Field");

                entity.HasOne(d => d.TranslateConstructor)
                    .WithMany(p => p.TranslateField)
                    .HasForeignKey(d => d.TranslateConstructorId)
                    .HasConstraintName("FK_TranslateField_TranslateConstructor");
            });

            modelBuilder.Entity<TranslateFieldGroup>(entity =>
            {
                entity.HasKey(e => new { e.FieldGroupId, e.TranslateConstructorId });

                entity.HasOne(d => d.FieldGroup)
                    .WithMany(p => p.TranslateFieldGroup)
                    .HasForeignKey(d => d.FieldGroupId)
                    .HasConstraintName("FK_TranslateFieldGroup_FieldGroup");

                entity.HasOne(d => d.TranslateConstructor)
                    .WithMany(p => p.TranslateFieldGroup)
                    .HasForeignKey(d => d.TranslateConstructorId)
                    .HasConstraintName("FK_TranslateFieldGroup_TranslateConstructor");
            });

            modelBuilder.Entity<TranslateFieldType>(entity =>
            {
                entity.HasKey(e => new { e.FieldTypeId, e.TranslateConstructorId });

                entity.HasOne(d => d.FieldType)
                    .WithMany(p => p.TranslateFieldType)
                    .HasForeignKey(d => d.FieldTypeId)
                    .HasConstraintName("FK_TranslateFieldType_FieldType");

                entity.HasOne(d => d.TranslateConstructor)
                    .WithMany(p => p.TranslateFieldType)
                    .HasForeignKey(d => d.TranslateConstructorId)
                    .HasConstraintName("FK_TranslateFieldType_TranslateConstructor");
            });

            modelBuilder.Entity<TranslateFieldValueFormattedText>(entity =>
            {
                entity.Property(e => e.Culture)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(e => e.Description).HasMaxLength(250);

                entity.Property(e => e.Value).IsRequired();

                entity.HasOne(d => d.CultureNavigation)
                    .WithMany(p => p.TranslateFieldValueFormattedText)
                    .HasPrincipalKey(p => p.Description)
                    .HasForeignKey(d => d.Culture)
                    .HasConstraintName("FK_TranslateFieldValueFormattedText_Culture");

                entity.HasOne(d => d.FieldValueFormattedText)
                    .WithMany(p => p.TranslateFieldValueFormattedText)
                    .HasForeignKey(d => d.FieldValueFormattedTextId)
                    .HasConstraintName("FK_TranslateFieldValueFormattedText_FieldValueFormattedText");
            });

            modelBuilder.Entity<TranslateFieldValueString>(entity =>
            {
                entity.Property(e => e.Culture)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(e => e.Description).HasMaxLength(250);

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.HasOne(d => d.CultureNavigation)
                    .WithMany(p => p.TranslateFieldValueString)
                    .HasPrincipalKey(p => p.Description)
                    .HasForeignKey(d => d.Culture)
                    .HasConstraintName("FK_TranslateFieldValueString_Culture");

                entity.HasOne(d => d.FieldValueString)
                    .WithMany(p => p.TranslateFieldValueString)
                    .HasForeignKey(d => d.FieldValueStringId)
                    .HasConstraintName("FK_TranslateFieldValueString_FieldValueString");
            });

            modelBuilder.Entity<TranslateFieldValueText>(entity =>
            {
                entity.Property(e => e.Culture)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(e => e.Description).HasMaxLength(250);

                entity.Property(e => e.Value)
                    .IsRequired()
                    .HasMaxLength(2500);

                entity.HasOne(d => d.CultureNavigation)
                    .WithMany(p => p.TranslateFieldValueText)
                    .HasPrincipalKey(p => p.Description)
                    .HasForeignKey(d => d.Culture)
                    .HasConstraintName("FK_TranslateFieldValueText_Culture");

                entity.HasOne(d => d.FieldValueText)
                    .WithMany(p => p.TranslateFieldValueText)
                    .HasForeignKey(d => d.FieldValueTextId)
                    .HasConstraintName("FK_TranslateFieldValueText_FieldValueText");
            });

            modelBuilder.Entity<TranslateHelp>(entity =>
            {
                entity.Property(e => e.Culture)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(e => e.Key)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.Value).IsRequired();

                entity.HasOne(d => d.CultureNavigation)
                    .WithMany(p => p.TranslateHelp)
                    .HasPrincipalKey(p => p.Description)
                    .HasForeignKey(d => d.Culture)
                    .HasConstraintName("FK_TranslateHelp_Culture");
            });

            modelBuilder.Entity<TranslateMobileApp>(entity =>
            {
                entity.Property(e => e.Culture)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(e => e.Key)
                    .IsRequired()
                    .HasMaxLength(250);

                entity.Property(e => e.Value).IsRequired();

                entity.HasOne(d => d.CultureNavigation)
                    .WithMany(p => p.TranslateMobileApp)
                    .HasPrincipalKey(p => p.Description)
                    .HasForeignKey(d => d.Culture)
                    .HasConstraintName("FK_TranslateMobileApp_Culture");
            });

            modelBuilder.Entity<TranslateObjectData>(entity =>
            {
                entity.HasKey(e => new { e.ObjectDataId, e.TranslateDataId });

                entity.HasOne(d => d.ObjectData)
                    .WithMany(p => p.TranslateObjectData)
                    .HasForeignKey(d => d.ObjectDataId)
                    .HasConstraintName("FK_TranslateObjectData_ObjectData");

                entity.HasOne(d => d.TranslateData)
                    .WithMany(p => p.TranslateObjectData)
                    .HasForeignKey(d => d.TranslateDataId)
                    .HasConstraintName("FK_TranslateObjectData_TranslateData");
            });

            modelBuilder.Entity<TranslateObjectType>(entity =>
            {
                entity.HasKey(e => new { e.ObjectTypeId, e.TranslateConstructorId });

                entity.HasOne(d => d.ObjectType)
                    .WithMany(p => p.TranslateObjectType)
                    .HasForeignKey(d => d.ObjectTypeId)
                    .HasConstraintName("FK_TranslateObjectType_ObjectType");

                entity.HasOne(d => d.TranslateConstructor)
                    .WithMany(p => p.TranslateObjectType)
                    .HasForeignKey(d => d.TranslateConstructorId)
                    .HasConstraintName("FK_TranslateObjectType_TranslateConstructor");
            });

            modelBuilder.Entity<TranslateSection>(entity =>
            {
                entity.HasKey(e => new { e.SectionId, e.TranslateConstructorId });

                entity.HasOne(d => d.Section)
                    .WithMany(p => p.TranslateSection)
                    .HasForeignKey(d => d.SectionId)
                    .HasConstraintName("FK_TranslateSection_Section");

                entity.HasOne(d => d.TranslateConstructor)
                    .WithMany(p => p.TranslateSection)
                    .HasForeignKey(d => d.TranslateConstructorId)
                    .HasConstraintName("FK_TranslateSection_TranslateConstructor");
            });

            modelBuilder.Entity<TranslateSectionGroup>(entity =>
            {
                entity.HasKey(e => new { e.SectionGroupId, e.TranslateConstructorId });

                entity.HasOne(d => d.SectionGroup)
                    .WithMany(p => p.TranslateSectionGroup)
                    .HasForeignKey(d => d.SectionGroupId)
                    .HasConstraintName("FK_TranslateSectionGroup_SectionGroup");

                entity.HasOne(d => d.TranslateConstructor)
                    .WithMany(p => p.TranslateSectionGroup)
                    .HasForeignKey(d => d.TranslateConstructorId)
                    .HasConstraintName("FK_TranslateSectionGroup_TranslateConstructor");
            });

            modelBuilder.Entity<TranslateSource>(entity =>
            {
                entity.HasKey(e => new { e.TranslateConstructorId, e.ObjectDataSourceId });

                entity.HasOne(d => d.ObjectDataSource)
                    .WithMany(p => p.TranslateSource)
                    .HasForeignKey(d => d.ObjectDataSourceId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TranslateSource_ObjectDataSource");

                entity.HasOne(d => d.TranslateConstructor)
                    .WithMany(p => p.TranslateSource)
                    .HasForeignKey(d => d.TranslateConstructorId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_TranslateSource_TranslateConstructor");
            });

            modelBuilder.Entity<TranslateTag>(entity =>
            {
                entity.Property(e => e.Culture)
                    .IsRequired()
                    .HasMaxLength(3);

                entity.Property(e => e.Value).IsRequired();

                entity.HasOne(d => d.CultureNavigation)
                    .WithMany(p => p.TranslateTag)
                    .HasPrincipalKey(p => p.Description)
                    .HasForeignKey(d => d.Culture)
                    .HasConstraintName("FK_TranslateTag_Culture");

                entity.HasOne(d => d.Tag)
                    .WithMany(p => p.TranslateTag)
                    .HasForeignKey(d => d.TagId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_TranslateTag_Tag");
            });

            modelBuilder.Entity<Translating>(entity =>
            {
                entity.Property(e => e.Culture).HasMaxLength(3);

                entity.Property(e => e.ResourceName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ResourceObject)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ResourceValue)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.HasOne(d => d.CultureNavigation)
                    .WithMany(p => p.Translating)
                    .HasPrincipalKey(p => p.Description)
                    .HasForeignKey(d => d.Culture)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_Translating_Culture");
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(e => e.DeptId)
                    .HasName("IX_FK_UserDept");

                entity.HasIndex(e => e.UserName)
                    .HasName("UK_User_UserName")
                    .IsUnique();

                entity.Property(e => e.Created).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.Email)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.FirstName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.LastLogin).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.LastName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.MiddleName)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PasswordHash)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.PhoneNumber)
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.Updated).HasDefaultValueSql("(getdate())");

                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.HasOne(d => d.Dept)
                    .WithMany(p => p.User)
                    .HasForeignKey(d => d.DeptId)
                    .HasConstraintName("FK_UserDept");
            });

            modelBuilder.Entity<UserBlock>(entity =>
            {
                entity.Property(e => e.Region)
                    .IsRequired()
                    .HasMaxLength(25)
                    .HasDefaultValueSql("('Center')");

                entity.Property(e => e.Show)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Updated)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.HasOne(d => d.Block)
                    .WithMany(p => p.UserBlock)
                    .HasForeignKey(d => d.BlockId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_UserBlock_ToBlock");
            });

            modelBuilder.Entity<UserLink>(entity =>
            {
                entity.Property(e => e.Title)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Updated)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Uri).HasMaxLength(2048);
            });

            modelBuilder.Entity<UserLogin>(entity =>
            {
                entity.HasIndex(e => new { e.Login, e.Time, e.Ip, e.SessionEndTime, e.UserId })
                    .HasName("IX_UserLogin_UserId");

                entity.Property(e => e.Browser)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Ip)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.SessionEndTime).HasColumnType("datetime");

                entity.Property(e => e.System)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Time).HasColumnType("datetime");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.UserLogin)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("FK_UserLogin_User");
            });

            modelBuilder.Entity<UserOptions>(entity =>
            {
                entity.HasIndex(e => e.UserId)
                    .HasName("UK_UserOptions_UserId")
                    .IsUnique();

                entity.Property(e => e.AdvancedOptions).IsUnicode(false);

                entity.Property(e => e.Color)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.ShowTutorial)
                    .IsRequired()
                    .HasDefaultValueSql("((1))");

                entity.Property(e => e.Updated)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");
            });

            modelBuilder.Entity<UserToken>(entity =>
            {
                entity.Property(e => e.Token)
                    .HasMaxLength(2500)
                    .IsUnicode(false);

                entity.Property(e => e.UserKey)
                    .IsRequired()
                    .HasMaxLength(32);

                entity.HasOne(d => d.User)
                    .WithMany(p => p.UserToken)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_UserToken_UserId");
            });
        }
    }
}
