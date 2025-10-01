using Online_Exam_System.Data;

namespace Online_Exam_System
{
	public class GetRequiredService
	{
		private readonly IServiceProvider _services;

		public GetRequiredService(IServiceProvider services)
        {
			_services = services;
		}
		
		
        public T GetService<T>()
		{
			using var scope = _services.CreateScope();

			var services = scope.ServiceProvider;

			return services.GetRequiredService<T>();

		}
	}
}
