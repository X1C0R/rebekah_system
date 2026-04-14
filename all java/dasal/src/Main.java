import java.util.*;
import java.util.Comparator;
class Task {
    String description;
    int priority;

    public Task(String description, int priority) {
        this.description = description;
        this.priority = priority;
    }

    @Override
    public String toString() {
        return "[Priority " + priority + "] " + description;
    }
}

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        PriorityQueue<Task> TaskQueue = new PriorityQueue<>(
                Comparator.comparingInt((Task i) -> i.priority).reversed()
        );

        System.out.println("Enter number of task: ");
        int n = sc.nextInt();
        sc.nextLine();

        for (int i = 0; i < n; i++){
            System.out.println("Enter description for Task " + (i + 1) + ": ");
            String Desc = sc.nextLine();

            System.out.println("Enter priority (1-10) " + (i + 1) + ": ");
            int prio = sc.nextInt();
            sc.nextLine();

            TaskQueue.add(new Task(Desc, prio));
        }

        System.out.println();
        System.out.println("Next Task " + TaskQueue.peek());

        System.out.println("Processing task in order of the priority: ");
        while (!TaskQueue.isEmpty()){
            System.out.println(TaskQueue.poll());
        }
        System.out.println("All the task has been process");


    }
}