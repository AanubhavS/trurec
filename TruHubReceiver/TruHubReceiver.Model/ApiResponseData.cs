using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TruHubReceiver.Model
{
    public class ApiResponse
    {
        public string Message { get; set; }
        public Details Details { get; set; }
        public int StatusCode { get; set; }
        public string Token { get; set; } = string.Empty;
    }
    public class Details
	{
		public int Id { get; set; }

		public string UserId { get; set; }
		public string UserEmail { get; set; }

		public string UserRole { get; set; }
		public string ProfilePic { get; set; }
		public string Name { get; set; }
		public string MobileNumber { get; set; }

	}
	public class ChannelApiResponse
	{
		public string Message { get; set; }
		public ChannelDetails? Details { get; set; }
		public int StatusCode { get; set; }
		
	}
	public class ChannelDetails
	{
		public int ID { get; set; }

		public string Logo { get; set; }
		public string Link { get; set; }
		public string ChannelName { get; set; }
		
	}
}
