using Sitecore.Data.Items;
using Sitecore.Workflows.Simple;
using Sitecore.SecurityModel;
using System;

namespace MyProject.Workflow
{
    public class AutoPublishAndRevertAction
    {
        public void Process(WorkflowPipelineArgs args)
        {
            if (args?.DataItem == null)
                return;

            Item item = args.DataItem;

            using (new SecurityDisabler())
            {
                // 1. Publish the item
                PublishItem(item);

                // 2. Move back to Initial state by setting workflow fields
                using (new EditContext(item))
                {
                    item[Sitecore.FieldIDs.Workflow] = "{1168A5EA-E8B6-4B92-A7E5-0337F966B8A3}";
                    item[Sitecore.FieldIDs.WorkflowState] = "{CF1795C6-BB9F-401B-96F0-F0617E472E04}";
                }
            }
        }

        private void PublishItem(Item item)
        {
            var options = new Sitecore.Publishing.PublishOptions(
                item.Database,
                Sitecore.Configuration.Factory.GetDatabase("web"),
                Sitecore.Publishing.PublishMode.SingleItem,
                item.Language,
                DateTime.Now);

            var publisher = new Sitecore.Publishing.Publisher(options)
            {
                Options = { RootItem = item, Deep = true }
            };

            publisher.Publish();
        }
    }
}
