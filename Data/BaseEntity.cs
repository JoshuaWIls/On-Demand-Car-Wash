namespace GreenCarWash.Data
{
    /// <summary>
    /// BaseEntity provides common audit fields inherited by all entity configs.
    /// </summary>
    public abstract class BaseEntity
    {
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedDate { get; set; }
    }
}
