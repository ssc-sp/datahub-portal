using System.ComponentModel.DataAnnotations;

namespace Datahub.Metadata.Model;

public class ApprovalForm
{
    public int ApprovalFormId { get; set; }
    public string Department_NAME { get; set; }
    public int Sector_ID { get; set; }
    public string Sector_NAME { get; set; }
    public int Branch_ID { get; set; }
    public string Branch_NAME { get; set; }
    public string Division_NAME { get; set; }
    public string Section_NAME { get; set; }
    public string Name_NAME { get; set; }
    public string Phone_TXT { get; set; }
    public string Email_EMAIL { get; set; }
    public string Dataset_Title_TXT { get; set; }
    public string Type_Of_Data_TXT { get; set; }
    public bool Misc_Compliant_FLAG { get; set; }
    public bool Authority_To_Release_FLAG { get; set; }
    public bool Private_Personal_Information_FLAG { get; set; }
    public bool Subject_To_Exceptions_Or_Eclusions_FLAG { get; set; }
    public bool Security_Compliant_FLAG { get; set; }
    public bool Can_Be_Released_For_Free_FLAG { get; set; }
    public bool Machine_Readable_FLAG { get; set; }
    public bool Non_Propietary_Format_FLAG { get; set; }
    public bool Localized_FLAG { get; set; }
    public bool Requires_Blanket_Approval_FLAG { get; set; }
    public bool Updated_On_Going_Basis_FLAG { get; set; }
    public bool Collection_Of_Datasets_FLAG { get; set; }
    public bool Approval_InSitu_FLAG { get; set; }
    public bool Approval_Other_FLAG { get; set; }
    public string Approval_Other_TXT { get; set; }
    public bool Confidentiality_FLAG { get; set; }
    public bool Privacy_Exemption_FLAG { get; set; }
    public bool Accessible_Format_FLAG { get; set; }
}
