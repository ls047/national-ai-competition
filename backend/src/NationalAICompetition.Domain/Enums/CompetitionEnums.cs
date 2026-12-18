namespace NationalAICompetition.Domain.Enums;

public enum TeamStatus
{
    Pending,
    Registered,
    Rejected,
    Disqualified
}

public enum ProjectTrack
{
    Software,
    Hardware
}

public enum ProjectStatus
{
    Draft,
    Submitted,
    UnderInitialReview,
    NeedsCorrection,
    Approved,
    Rejected,
    UnderEvaluation,
    Qualified,
    NotQualified
}

public enum TechnicalReviewStatus
{
    Pending,
    Approved,
    Rejected,
    NeedsCorrection
}

public enum EvaluationStatus
{
    Draft,
    Submitted
}

public enum IpasAnalysisStatus
{
    Pending,
    Running,
    Completed,
    Failed
}
