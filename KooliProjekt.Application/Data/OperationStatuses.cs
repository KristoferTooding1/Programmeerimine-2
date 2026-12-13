namespace KooliProjekt.Application.Data
{
    // Operatsiooni staatused, mida kasutatakse ka filtrites (IsCompleted, InService)
    public static class OperationStatuses
    {
        public const string Completed = "Teostatud";
        public const string InProgress = "Töös";
        public const string Waiting = "Ootel";
    }
}
