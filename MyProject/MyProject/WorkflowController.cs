using Sitecore.Data;
using Sitecore.Data.Items;
using Sitecore.Data.Masters;
using Sitecore.SecurityModel;
using Sitecore.Workflows.Simple;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace MyProject.Api
{    
    public class ExecuteController : ApiController
    {
        [HttpGet]
        [Route("sitecore/api/ssc/workflow/execute")]
        public HttpResponseMessage ExecuteWorkflowCommand(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
                return Request.CreateResponse(HttpStatusCode.BadRequest, "Missing itemId or commandId");
            var masterDb = Sitecore.Configuration.Factory.GetDatabase("master");
            using (new SecurityDisabler())
            {
                Item item = masterDb.GetItem(new ID(itemId));
                if (item == null)
                    return Request.CreateResponse(HttpStatusCode.NotFound, "Missing itemId or commandId");

                // Set workflow and move to Auto state
                using (new EditContext(item))
                {
                    item[Sitecore.FieldIDs.Workflow] = "{1168A5EA-E8B6-4B92-A7E5-0337F966B8A3}";
                    item[Sitecore.FieldIDs.WorkflowState] = "{0E70769F-4033-4215-BB05-D0F4017B5D5D}";
                }

                var action = new MyProject.Workflow.AutoPublishAndRevertAction();
                var args = new WorkflowPipelineArgs(item, null,null);
                action.Process(args);

                return Request.CreateResponse(HttpStatusCode.OK, "Item moved successfully");
            }
        }
    }
}
