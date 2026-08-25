namespace Behavioural_State
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initial state is Approve
            ApprovalContext context = new ApprovalContext();

            // Process the request, approve it
            context.SetState(new ApproveState());
            context.HandleRequest();

            // Now, let's test the reject state
            context.SetState(new RejectState());
            context.HandleRequest(); // Reject the request

            // The request is in the final state now
            context.HandleRequest();
        }
    }


    public interface IApprovalState
    {
        void HandleRequest(ApprovalContext context);
    }

    public class ApproveState : IApprovalState
    {
        public void HandleRequest(ApprovalContext context)
        {
            Console.WriteLine("Request Approved.");
            context.SetState(new FinalState());
        }
    }

    public class RejectState : IApprovalState
    {
        public void HandleRequest(ApprovalContext context)
        {
            Console.WriteLine("Request Rejected.");
            context.SetState(new FinalState());
        }
    }

    public class FinalState : IApprovalState
    {
        public void HandleRequest(ApprovalContext context)
        {
            Console.WriteLine("Request is in the final state. No further actions are allowed.");
        }
    }

    public class ApprovalContext
    {
        private IApprovalState _currentState;

        public ApprovalContext()
        {
           
        }

        public void SetState(IApprovalState state)
        {
            _currentState = state;
        }

        public void HandleRequest()
        {
            _currentState.HandleRequest(this);
        }
    }
}
