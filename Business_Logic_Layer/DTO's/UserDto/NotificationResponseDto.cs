namespace Business_Logic_Layer.DTO_s
{
   
    public class NotificationResponseDto
    {
       
        public int Id { get; set; }

        
        public string Channel { get; set; } = "";

        
        public string Type { get; set; } = "";

       
        public string Payload { get; set; } = "";

     
        public string Status { get; set; } = "";

        
        public DateTime? SentAt { get; set; }

        
        public DateTime CreatedAt { get; set; }

        
        public bool IsRead { get; set; } = false;
    }
}
