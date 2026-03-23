# Backend Engineering Exercise — Order Discount Service

> **Time expectation:** 60–90 minutes (120 minutes maximum)
> **Language:** C# / .NET 8
> **Submission:** Return this repository with your changes

---

## Overview

You are working on the backend of an e-commerce platform. Your task is to implement a discount calculation service that determines how much discount a customer receives on an order, and to clean up some legacy code that has been causing maintenance problems.

There is no single "correct" architecture — we are interested in how you think, how you structure code, and how well your solution can grow.

---

## Part 1 — Implement the Discount Service

### Your task

Open `src/DiscountEngine.Core/Services/DiscountService.cs`.

You will find a class with a single method:

```csharp
public DiscountResult Calculate(Order order, Customer customer)
```

Implement this method so that it correctly applies all the business rules below and returns a populated `DiscountResult`.

You are free to:
- Add constructor parameters and any dependencies you see fit
- Create new classes, interfaces, or files anywhere in `src/DiscountEngine.Core/`
- Structure the internals however you think is best

You must not:
- Change the signature of `Calculate`
- Modify the files in `Models/`

---

### Business rules

All applicable discounts stack — they are added together — and the combined total is capped regardless of how many rules fire.

#### 1. Loyalty tier discount

Customers are grouped into loyalty tiers based on their account history. Customers with no tier receive nothing. Silver members get a small discount (5%). Gold members get a noticeably larger one (10%). Platinum members receive the most generous tier reward (15%).

The customer's tier is available on the `Customer` object.

#### 2. New customer discount

Customers who are brand new to the platform — those who signed up within the last month — receive a welcome discount (10%). The clock starts on their registration date. Once that first thirty-day window closes, the discount no longer applies.

Registration date is available on the `Customer` object.

#### 3. Order value discount

We reward customers for spending more. Very small orders receive nothing. Crossing fifty pounds triggers a small discount (5%). Spending more than a hundred pounds earns a more meaningful reduction (10%). Orders over two hundred pounds qualify for the highest volume tier (15%). Only one band applies per order — whichever is the highest the order qualifies for — they do not stack with each other.

The order total is available on the `Order` object.

#### 4. Coupon code discount

Customers can apply a promotional code at checkout. The following codes are currently active in the system: `SAVE10` gives ten percent off (10%), `SAVE20` gives twenty percent off (20%), and `WELCOME15` gives fifteen percent off (15%). Any code not on that list is silently ignored — no error, no discount.

The coupon code, if provided, is available on the `Customer` object.

#### 5. Cap rule

Once all applicable discounts are summed, the result is capped at thirty percent (30%). No customer can receive more than that, regardless of how many rules fire.

---

### Expected result

Your `Calculate` method should return a `DiscountResult` with:
- `DiscountPercentage` — the final combined percentage
- `DiscountAmount` — the monetary amount saved
- `FinalAmount` — what the customer pays
- `AppliedReasons` — a list of human-readable strings describing which discounts were applied

---

## Part 2 — Refactor Legacy Code

Open `src/DiscountEngine.Core/Legacy/LegacyOrderProcessor.cs`.

This is a real piece of legacy code. It was written quickly, it mostly works, and it has never been properly cleaned up. It is now causing problems: it is hard to test, hard to change safely, and hard to understand.

**Your task:** Refactor this code into a cleaner design.

## Deliverables

| Item                                         | Required            |
| -------------------------------------------- | ------------------- |
| `DiscountService.cs` implemented             | ✅ Required          |
| `DiscountEngine.App` produces correct output | ✅ Required          |
| Refactored version of `LegacyOrderProcessor` | ✅ Required          |
| Additional classes/interfaces you designed   | Optional            |
| Unit tests you write yourself                | Optional but valued |

---

## Project structure

```
DiscountEngine.sln
│
├─ src/
   ├── DiscountEngine.Core/
   │   ├── Interfaces/
   │   │   └── IDiscountService.cs
   │   ├── Models/                   ← Do not modify
   │   │   ├── Customer.cs
   │   │   ├── CustomerTier.cs
   │   │   ├── DiscountResult.cs
   │   │   ├── Order.cs
   │   │   └── OrderItem.cs
   │   ├── Services/
   │   │   └── DiscountService.cs    ← Part 1
   │   └── Legacy/
   │       └── LegacyOrderProcessor.cs   ← Part 2
   │
   └── DiscountEngine.App/           ← Runnable console app
       └── Program.cs                ← DI setup — update if you add dependencies
```

### Running the app

Once you implement `DiscountService`, the five scenarios will print with correct discount values.

---

## Notes

- Target: .NET 8 / C# 12
- You may add NuGet packages to `DiscountEngine.Core` if you have a good reason
- There is no right or wrong structure — we want to see how you think