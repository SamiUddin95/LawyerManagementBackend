namespace Lawyer.Repository.Enums
{
    public enum CaseType
    {
        Criminal,
        Civil
    }

    public enum SubmissionMethod
    {
        UploadDocument,
        WhatsApp
    }

    public enum AppointmentType
    {
        VideoCall,
        WalkIn
    }

    public enum CaseStatus
    {
        Pending,
        Approved,
        Rejected,
        Disposed
    }
}
