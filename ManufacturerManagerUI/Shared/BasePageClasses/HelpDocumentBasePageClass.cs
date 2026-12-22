namespace ManufacturerManagerUI.Shared.BasePageClasses;

public class HelpDocumentBasePageClass : BasePageClass
{
    protected BreadcrumbItem GetHelpDocumentHomeBreadcrumbItem(bool isDisabled = false)
    {
        return new("Help Documents", "/helpdocuments/index", isDisabled);
    }
}
