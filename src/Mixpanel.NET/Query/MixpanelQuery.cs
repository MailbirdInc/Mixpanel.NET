using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mixpanel.NET.Query
{
    public class MixpanelQuery : IQuery
    {
        private QueryOptions _options;
        private IMixpanelHttp _http;
        private string _projectId;

        public MixpanelQuery(string projectId, string saUsername, string saSecret, IMixpanelHttp http = null, QueryOptions options = null)
        {
            this._projectId = projectId;
            this._http = http ?? new MixpanelHttp(saUsername, saSecret);
            this._options = options ?? new QueryOptions();
        }

        public string Query(string method, IDictionary<string, object> properties)
        {
            var queryParam = string.Format("?project_id={0}", _projectId);
            var body = "";
            foreach (var value in properties.OrderBy(v => v.Key))
            {
                if (!string.IsNullOrWhiteSpace(body))
                    body += "&";

                body += value.Key + "=" + Uri.EscapeUriString(value.Value.ToString());
            }

            return _http.Post(Resources.Query(method, _options.ProxyUrl) + queryParam, body);
        }
    }
}
