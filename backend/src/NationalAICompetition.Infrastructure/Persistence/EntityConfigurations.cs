using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NationalAICompetition.Domain.Entities;
using NationalAICompetition.Infrastructure.Identity;

namespace NationalAICompetition.Infrastructure.Persistence;

internal sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> entity)
    {
        entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
    }
}

internal sealed class TeamConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> entity)
    {
        entity.ToTable("Teams");
        entity.Property(x => x.Name).HasMaxLength(150).IsRequired();
        entity.Property(x => x.Governorate).HasMaxLength(100).IsRequired();
        entity.Property(x => x.Institution).HasMaxLength(200).IsRequired();
        entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        entity.HasIndex(x => x.LeaderId);
        entity.HasIndex(x => x.Governorate);
        entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.LeaderId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> entity)
    {
        entity.ToTable("TeamMembers");
        entity.Property(x => x.MemberRole).HasMaxLength(50).IsRequired();
        entity.HasIndex(x => new { x.TeamId, x.UserId }).IsUnique();
        entity.HasOne(x => x.Team).WithMany(x => x.Members).HasForeignKey(x => x.TeamId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ProjectConfiguration : IEntityTypeConfiguration<Project>
{
    public void Configure(EntityTypeBuilder<Project> entity)
    {
        entity.ToTable("Projects");
        entity.Property(x => x.Title).HasMaxLength(300).IsRequired();
        entity.Property(x => x.ProjectCode).HasMaxLength(32);
        entity.Property(x => x.Track).HasConversion<string>().HasMaxLength(32);
        entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        entity.HasIndex(x => x.TeamId).IsUnique();
        entity.HasIndex(x => x.Status);
        entity.HasIndex(x => x.Track);
        entity.HasIndex(x => x.ProjectCode).IsUnique().HasFilter("\"ProjectCode\" IS NOT NULL");
        entity.HasOne(x => x.Team).WithOne(x => x.Project).HasForeignKey<Project>(x => x.TeamId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class ProjectSubmissionConfiguration : IEntityTypeConfiguration<ProjectSubmission>
{
    public void Configure(EntityTypeBuilder<ProjectSubmission> entity)
    {
        entity.ToTable("ProjectSubmissions");
        entity.Property(x => x.Sha256Hash).HasMaxLength(64).IsRequired();
        entity.Property(x => x.RepositoryUrl).HasMaxLength(500);
        entity.HasIndex(x => new { x.ProjectId, x.VersionNumber }).IsUnique();
        entity.HasOne(x => x.Project).WithMany(x => x.Submissions).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class TechnicalReviewConfiguration : IEntityTypeConfiguration<TechnicalReview>
{
    public void Configure(EntityTypeBuilder<TechnicalReview> entity)
    {
        entity.ToTable("TechnicalReviews");
        entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        entity.HasOne(x => x.Project).WithMany(x => x.TechnicalReviews).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.ReviewerId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class JudgeProfileConfiguration : IEntityTypeConfiguration<JudgeProfile>
{
    public void Configure(EntityTypeBuilder<JudgeProfile> entity)
    {
        entity.ToTable("Judges");
        entity.Property(x => x.Specialization).HasMaxLength(200).IsRequired();
        entity.HasIndex(x => x.UserId).IsUnique();
        entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class JudgeAssignmentConfiguration : IEntityTypeConfiguration<JudgeAssignment>
{
    public void Configure(EntityTypeBuilder<JudgeAssignment> entity)
    {
        entity.ToTable("JudgeAssignments");
        entity.HasIndex(x => new { x.ProjectId, x.JudgeId }).IsUnique();
        entity.HasOne(x => x.Project).WithMany(x => x.JudgeAssignments).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.Judge).WithMany(x => x.Assignments).HasForeignKey(x => x.JudgeId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class EvaluationCriterionConfiguration : IEntityTypeConfiguration<EvaluationCriterion>
{
    public void Configure(EntityTypeBuilder<EvaluationCriterion> entity)
    {
        entity.ToTable("EvaluationCriteria");
        entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
        entity.Property(x => x.MaxScore).HasPrecision(5, 2);
        entity.Property(x => x.Track).HasConversion<string>().HasMaxLength(32);
    }
}

internal sealed class EvaluationConfiguration : IEntityTypeConfiguration<Evaluation>
{
    public void Configure(EntityTypeBuilder<Evaluation> entity)
    {
        entity.ToTable("Evaluations");
        entity.Property(x => x.TotalScore).HasPrecision(6, 2);
        entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(32);
        entity.HasIndex(x => new { x.ProjectId, x.JudgeId }).IsUnique();
        entity.HasOne(x => x.Project).WithMany(x => x.Evaluations).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.Judge).WithMany(x => x.Evaluations).HasForeignKey(x => x.JudgeId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class EvaluationScoreConfiguration : IEntityTypeConfiguration<EvaluationScore>
{
    public void Configure(EntityTypeBuilder<EvaluationScore> entity)
    {
        entity.ToTable("EvaluationScores");
        entity.Property(x => x.Score).HasPrecision(5, 2);
        entity.HasIndex(x => new { x.EvaluationId, x.CriteriaId }).IsUnique();
        entity.HasOne(x => x.Evaluation).WithMany(x => x.Scores).HasForeignKey(x => x.EvaluationId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.Criterion).WithMany(x => x.Scores).HasForeignKey(x => x.CriteriaId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class IpasReportConfiguration : IEntityTypeConfiguration<IpasReport>
{
    public void Configure(EntityTypeBuilder<IpasReport> entity)
    {
        entity.ToTable("IpasReports");
        entity.Property(x => x.AnalysisStatus).HasConversion<string>().HasMaxLength(32);
        entity.Property(x => x.Sha256Hash).HasMaxLength(64);
        entity.Property(x => x.Languages).HasColumnType("jsonb");
        entity.Property(x => x.Frameworks).HasColumnType("jsonb");
        entity.Property(x => x.CodeStatistics).HasColumnType("jsonb");
        entity.Property(x => x.SecurityFindings).HasColumnType("jsonb");
        entity.Property(x => x.SimilarityResults).HasColumnType("jsonb");
        entity.Property(x => x.PerformanceResults).HasColumnType("jsonb");
        entity.HasOne(x => x.Project).WithMany(x => x.IpasReports).HasForeignKey(x => x.ProjectId).OnDelete(DeleteBehavior.Cascade);
        entity.HasOne(x => x.Submission).WithMany(x => x.IpasReports).HasForeignKey(x => x.SubmissionId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> entity)
    {
        entity.ToTable("Notifications");
        entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
        entity.HasIndex(x => x.UserId);
        entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> entity)
    {
        entity.ToTable("AuditLogs");
        entity.Property(x => x.Action).HasMaxLength(100).IsRequired();
        entity.Property(x => x.EntityType).HasMaxLength(100).IsRequired();
        entity.Property(x => x.Details).HasColumnType("jsonb");
        entity.HasIndex(x => x.CreatedAt);
        entity.HasOne<ApplicationUser>().WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class CompetitionConfiguration : IEntityTypeConfiguration<Competition>
{
    public void Configure(EntityTypeBuilder<Competition> entity)
    {
        entity.ToTable("Competitions");
        entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
    }
}
