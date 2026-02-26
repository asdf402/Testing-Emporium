# Aurora's Emporium

I need an inventory management system.

## General

- The inventory management system is provided as a .NET library.
  - Any method throws appropriate exceptions on invalid use.
  - Any names are case insensitive.
- I want to manage an indefinite number of individual items.
- Items are stored in extradimensional storage areas of infinite capacity.
- Transactions are not logged.
- All dates are naive (timezone agnostic).

## Operations

Items can be

- added,
- listed,
- exported,
- depreciated (automagically),
- disintegrated (automagically), and
- sold.

### Listing

- Items can be listed sorted by
  - sell by date
  - price
  - quality
  - name (FQN).

### Export

- The current stock of items can be exported to CSV (English Excel compliant).

## Item Properties

- All items have `Name` of arbitrary length consisting of printable characters (ISO 8859-1).
- All items have a `SellIn` duration when they are entered into the system.
  - Duration is measured in _days_.
  - Duration is a positive integer.
- All items have an `Added` date.
- All items have a `Quantity` (arbitrary positive integer).
- All items have a decimal price (two fractional digits, business rounding) assigned to them.
  - The initial price is determined when the item is added.
  - The final price is determined based on a formula provided when adding the item (polynomial).
    - In plain text.
    - Initial price is designed as `p`.
    - Quality is designed as `q`.
    - e.g. `p + 2*q^2 - 3*q + 5`

### Quality

- All items have a `Quality` that degrades over time.
  - Quality is a numeric value indicating the value of an item.
  - A higher value means the item is more expensive.
  - Quality cannot go lower than `0`.
    - Items with quality `0` can no longer be sold and are disintegrated automagically.
    - No items with quality `0` may be added to the system.
  - Quality cannot go higher than `69`.
  - Starting quality is determined when adding an item.
  - Items degrade twice as fast after their sell by date.
  - Quality is updated simultaneously for all items.
- Item quality is adapted every day at dusk.
  - Item quality is lowered by `1` every day.
  - Items start degrading as soon as they are added to the system.

## Item Types

- *Aged*, *Legendary*, and *Toxic* are mutually exclusive properties.

### Aged

- *Aged* items increase in quality as their sell by date approaches.
  - They still degrade _after_ their sell by date.
  - They are identified by the name prefix `Vintage`.

### Limited Offer

- *Limited offer* items are *Aged* items whose quality drops to `0` as their sell by date arrives.
  - They are identified by the name prefix `Limited`.

### Legendary

- *Legendary* items do not degrade in quality and never have to be sold.
  - *Legendary* items are identified by quality `70`.
  - *Legendary* items are unique and have an additional suffix.
    e.g. `Loaf of Bread _of Smiting +8_`. Uniqueness is determined by name `base + legendary suffix`.

### Toxic

- *Toxic* items have a negative price.
  - While *toxic* items are stocked, other items' quality is adapted twice as fast.
    - Aged items no longer increase in quality while *toxic* items are stocked.
      - They decrease like normal items.
  - Multiple *toxic* items multiply the effect.
  - *Toxic* items cannot be sold on the same day they are stocked.
  - The `quality` of toxic items increases each day.