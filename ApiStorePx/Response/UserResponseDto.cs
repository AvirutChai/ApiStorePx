namespace ApiStorePx.Response
{
    // ห้ามส่ง PasswordHash ออกไปหน้าเว็บ
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        /// <summary>เป็นบัญชีของคนที่เรียก API นี้</summary>
        public bool IsMe { get; set; }
    }
}
