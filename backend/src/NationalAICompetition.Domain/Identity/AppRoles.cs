namespace NationalAICompetition.Domain.Identity;

public static class AppRoles
{
    public const string SuperAdministrator = "SuperAdministrator";
    public const string OrganizationAdministrator = "OrganizationAdministrator";
    public const string TechnicalCommittee = "TechnicalCommittee";
    public const string Judge = "Judge";
    public const string Participant = "Participant";

    public const string Admins = $"{SuperAdministrator},{OrganizationAdministrator}";
    public const string Reviewers = $"{SuperAdministrator},{OrganizationAdministrator},{TechnicalCommittee}";
    public const string ProjectReaders = $"{Reviewers},{Participant}";
    public const string ReportReaders = $"{Reviewers},{Judge}";

    public static readonly string[] All =
    [
        SuperAdministrator,
        OrganizationAdministrator,
        TechnicalCommittee,
        Judge,
        Participant
    ];
}
