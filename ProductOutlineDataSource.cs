namespace vues_hierarchiques;

public class ProductOutlineDataSource : NSOutlineViewDataSource
{
    #region Public Variables
    public List<Product> Products = new List<Product>();
    #endregion

    #region Constructors
    public ProductOutlineDataSource ()
    {
    }
    #endregion

    #region Override Methods
    public override nint GetChildrenCount (NSOutlineView outlineView, NSObject item)
    {
        if (item == null) {
            return Products.Count;
        } else {
            return ((Product)item).Products.Count;
        }

    }

    public override NSObject GetChild (NSOutlineView outlineView, nint childIndex, NSObject item)
    {
        int index = (int)childIndex;

        if (item == null) {
            return Products[index];
        } else {
            return ((Product)item).Products[index];
        }
    }

    public override bool ItemExpandable (NSOutlineView outlineView, NSObject item)
    {
        if (item == null) {
            return Products [0].IsProductGroup;
        } else {
            return ((Product)item).IsProductGroup;
        }

    }
    #endregion
    
   #region Sort Methods
   public void Sort(string key, bool ascending) {

       // Take action based on key
       switch (key) {
           case "Title":
               if (ascending) {
                   Products.Sort ((x, y) => x.Title.CompareTo (y.Title));
               } else {
                   Products.Sort ((x, y) => -1 * x.Title.CompareTo (y.Title));
               }
               break;
       }
   }
   
   public override void SortDescriptorsChanged (NSOutlineView tableView, NSSortDescriptor[] oldDescriptors)
   {
       // Sort the data => On passe ici au deuxième clique sur Product ou Details
       if (oldDescriptors.Length > 0) {
           // Update sort
           Sort (oldDescriptors [0].Key, oldDescriptors [0].Ascending);
       } else {
           // Grab current descriptors and update sort => On passe par ici lors du premier clique sur Product ou Details
           NSSortDescriptor[] tbSort = tableView.SortDescriptors;
           Sort (tbSort[0].Key, tbSort[0].Ascending);
       }

       // Refresh table
       tableView.ReloadData ();
   }
   #endregion
}