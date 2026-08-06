namespace UnitySteer.Helpers
{
	public class SteeringEvent<T>
	{
		public string Action { get; set; }

		public T Parameter { get; set; }

		public Steering Sender { get; set; }

		public SteeringEvent(Steering sender, string action, T parameter)
		{
			Sender = sender;
			Action = action;
			Parameter = parameter;
		}
	}
}
