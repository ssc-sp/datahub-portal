using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Datahub.Core.Model.Projects;

namespace Datahub.Core.Model.Users
{
    /// <summary>
    /// Represents an invite request for an external user, identified by their OID.
    /// Captures when the request was made and its content/payload.
    /// </summary>
    public class WorkspaceInvitation
    {
        /// <summary>
        /// Gets or sets the unique identifier for the invite request.
        /// </summary>
        public int RequestID { get; set; }

        /// <summary>
        /// Gets or sets the navigation to the related external user.
        /// </summary>
        public ExternalUser User { get; set; } = null!;

        /// <summary>
        /// Gets or sets the navigation to the user who created the invite request. This is used for auditing purposes to track who initiated the invitation.
        /// </summary>
        public PortalUser InvitedBy { get; set; } = null!;

        /// <summary>
        /// Gets or sets the workspace (project) this invite targets.
        /// </summary>
        public Datahub_Project Project { get; set; } = null!;

        /// <summary>
        /// Gets or sets the invitation token associated with the invite request.
        /// </summary>
        public required Guid InvitationToken { get; set; } = Guid.NewGuid();

        /// <summary>
        /// Gets or sets the email address of the invited user.
        /// </summary>
        public required string InvitedEmail { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating the expiration timestamp of the invitation token.
        /// </summary>
        public DateTimeOffset InvitationExpiry { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the invitation token has been accepted.
        /// </summary>
        public DateTimeOffset? InvitationTokenAccepted { get; set; }

        /// <summary>
        /// Gets or sets the invitation code associated with the invite request.
        /// </summary>
        public string InvitationCode { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the invitation code has been accepted.
        /// </summary>
        public DateTimeOffset? InvitationCodeAccepted { get; set; }

        /// <summary>
        /// Gets or sets the role expiry to apply when this invitation reactivates a deactivated user.
        /// A null value indicates that this is not a reactivation invitation.
        /// </summary>
        public DateTimeOffset? ReactivationAccountExpiry { get; set; }

        /// <summary>
        /// Gets or sets the role expiry to apply to the workspace role when this invitation is accepted.
        /// </summary>
        public DateTimeOffset? RoleExpiryDate { get; set; }

        /// <summary>
        /// Gets or sets the OIDC subject identifier of the invited user for auditing purposes
        /// </summary>
        public string? ExternalSubjectInvited { get; set; }

        /// <summary>
        /// Gets or sets the reason for inviting the external user. Used for auditing purposes. Can be "Initial Invitation", "Email change", "Status change", etc.
        /// </summary>
        public required string InvitationRationale_EN { get; set; }

        /// <summary>
        /// Gets or sets the timestamp for when the invite request was created.
        /// </summary>
        public DateTimeOffset Request_DT { get; set; }

        /// <summary>
        /// Gets or sets the project role that is being requested.
        /// </summary>
        public required Project_Role Requested_Role { get; set; } = null!;

        /// <summary>
        /// Gets or sets the timestamp for concurrency control.
        /// </summary>
        public byte[]? Timestamp { get; set; }
    }
}
