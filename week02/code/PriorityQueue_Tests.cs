using Microsoft.VisualStudio.TestTools.UnitTesting;

// TODO Problem 2 - Write and run test cases and fix the code to match requirements.

[TestClass]
public class PriorityQueueTests
{
    [TestMethod]
    // Scenario: Add items with different priorities and ensure the highest is removed.
    // Expected Result: "High" (Priority 10) should be returned first.
    // Defect(s) Found: The original code failed to remove the item from the list.
    public void TestPriorityQueue_1()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("Low", 1);
        priorityQueue.Enqueue("High", 10);
        priorityQueue.Enqueue("Medium", 5);

        var result = priorityQueue.Dequeue();
        Assert.AreEqual("High", result);
    }

    [TestMethod]
    // Scenario: Add two items with the same high priority.
    // Expected Result: The first one added (FIFO) should be removed first.
    // Defect(s) Found: The original code used >= which picked the last item instead of the first.
    public void TestPriorityQueue_2()
    {
        var priorityQueue = new PriorityQueue();
        priorityQueue.Enqueue("First", 5);
        priorityQueue.Enqueue("Second", 5);

        var result = priorityQueue.Dequeue();
        Assert.AreEqual("First", result);
    }

    [TestMethod]
    // Scenario: Try to Dequeue from an empty queue.
    // Expected Result: Should throw InvalidOperationException with "The queue is empty."
    // Defect(s) Found: None (This part was working).
    public void TestPriorityQueue_3()
    {
        var priorityQueue = new PriorityQueue();
        try {
            priorityQueue.Dequeue();
            Assert.Fail("Should have thrown an exception");
        }
        catch (InvalidOperationException ex) {
            Assert.AreEqual("The queue is empty.", ex.Message);
        }
    }
}