#pragma once

#include <cstddef>
#include <deque>
#include <functional>
#include <mutex>

namespace helios {

// Thread-safe queue drained exclusively on the Unreal game thread inside UWorld::Tick.
class GameThreadQueue {
public:
    using Task = std::function<void()>;

    void Enqueue(Task task) {
        if (!task) {
            return;
        }
        std::lock_guard<std::mutex> lock(mutex_);
        queue_.push_back(std::move(task));
    }

    // Executes up to max_per_tick tasks and returns how many ran.
    std::size_t Drain(std::size_t max_per_tick = 64) {
        std::deque<Task> batch;
        {
            std::lock_guard<std::mutex> lock(mutex_);
            std::size_t count = 0;
            while (!queue_.empty() && count < max_per_tick) {
                batch.push_back(std::move(queue_.front()));
                queue_.pop_front();
                ++count;
            }
        }

        for (auto& task : batch) {
            task();
        }
        return batch.size();
    }

    std::size_t Size() const {
        std::lock_guard<std::mutex> lock(mutex_);
        return queue_.size();
    }

private:
    mutable std::mutex mutex_;
    std::deque<Task> queue_;
};

}  // namespace helios
