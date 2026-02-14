# Day 6: Reflection & Custom Attributes

## 🎯 Learning Objectives
- Creating custom metadata tags using `System.Attribute`.
- Using **Reflection** (`System.Reflection`) to inspect objects at runtime.
- Building a generic validation engine that mimics ASP.NET DataAnnotations.

## 📝 The Challenge: "Hardware Validator"
**Goal:** dynamic validation of properties without hardcoded `if` statements.

**Components:**
1. `[ValidRange(min, max)]`: The metadata tag.
2. `ConfigurationValidator`: The engine that loops through properties, finds the tag, and checks the value.

## 🧠 Key Concepts
- **Attributes are Inert:** They do nothing until you read them via Reflection.
- **Runtime Inspection:** `obj.GetType().GetProperties()` allows us to see inside any object.