namespace vues_hierarchiques;

public class ProductOutlineDelegate : NSOutlineViewDelegate
{
    #region Constants
    private const string CellIdentifier = "ProdCell";
    #endregion

    #region Private Variables
    private ProductOutlineDataSource DataSource;
    #endregion

    #region Constructors
    public ProductOutlineDelegate (ProductOutlineDataSource datasource)
    {
        this.DataSource = datasource;
    }
    #endregion

    #region Override Methods

    public override NSView GetView (NSOutlineView outlineView, NSTableColumn tableColumn, NSObject item) {
        // This pattern allows you reuse existing views when they are no-longer in use.
        // If the returned view is null, you instance up a new view
        // If a non-null view is returned, you modify it enough to reflect the new data
        NSTextField view = (NSTextField)outlineView.MakeView (CellIdentifier, this);
        if (view == null) {
            view = new NSTextField ();
            view.Identifier = CellIdentifier;
            view.BackgroundColor = NSColor.Clear;
            view.Bordered = false;
            view.Selectable = false;
            view.Editable = false;
        }

        // Cast item
        var product = item as Product;

        // Setup view based on the column selected
        switch (tableColumn.Title) {
            case "Product":
                view.StringValue = product.Title;
                break;
            case "Details":
                view.StringValue = product.Description;
                break;
        }

        return view;
    }
    #endregion
    
}