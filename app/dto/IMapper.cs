using SimpleEDMS.dto.response;
using SimpleEDMS.model;

namespace SimpleEDMS.dto;

public interface IMapper
{
    WorkerResponse Map(Worker worker);
    AuthResponse Map(Worker worker, AuthToken token);
    DocumentSummaryResponse MapSummary(Document document);
    DocumentDetailsResponse MapDetails(Document document);
    DocumentFlowResponse Map(DocumentFlow flow);
    InboxDocumentResponse MapInbox(Document document, DocumentFlow activeFlow);
    AuditLogResponse Map(AuditLog log);
}
