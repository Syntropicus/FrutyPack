using System.Runtime.Serialization;
using System.ServiceModel;
namespace CoreWCF;

[ServiceContract]
public interface IQueryService {
    [OperationContract]
    bool LoginHandler(string email, string password);
    
    // Use a data contract as illustrated in the sample below to add composite types to service operations.
    [DataContract]
    public class AppReply
    {
        bool success = true;
        string message = "";

        [DataMember]
        public bool Success
        {
            get { return success; }
            set { success = value; }
        }

        [DataMember]
        public string Message
        {
            get { return message; }
            set { message = value; }
        }
    }
}