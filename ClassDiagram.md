# مخطط الأصناف

```mermaid
classDiagram
    class database_connection {
        +GetConnection() SqlConnection
    }

    class FoodItem {
        +int ItemID
        +string ItemName
        +string Category
        +decimal Price
        +bool IsAvailable
        +AddItem() void
        +UpdateItem() void
        +DeleteItem() void
        +GetAll() DataTable
    }

    class Form1 {
        -FoodItem foodItem
        +Form1()
        -ReloadItems() void
        -ClearFields() void
        -RefreshButtons() void
    }

    Form1 --> FoodItem : يستدعي
    FoodItem --> database_connection : ينشئ اتصالاً
```
