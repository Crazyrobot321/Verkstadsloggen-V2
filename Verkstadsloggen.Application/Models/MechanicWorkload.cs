namespace Verkstadsloggen.Application.Models
{
    public record MechanicWorkload(Guid? MechanicId, string Name, int NotStarted, int InProgress, int Completed)
    {
        public int Total => NotStarted + InProgress + Completed;
    }
}