import { getStatusClass, getStatusColor, getProgressWidth, getProgressColor } from './status.utils';
import { TaskStatus } from '../models/task.model';

describe('Status Utils', () => {
  describe('getStatusClass', () => {
    it('should return status-pending for Pending', () => {
      expect(getStatusClass('Pending')).toBe('status-pending');
    });

    it('should return status-in-progress for InProgress', () => {
      expect(getStatusClass('InProgress')).toBe('status-in-progress');
    });

    it('should return status-completed for Completed', () => {
      expect(getStatusClass('Completed')).toBe('status-completed');
    });

    it('should return empty string for unknown status', () => {
      expect(getStatusClass('Unknown')).toBe('');
    });
  });

  describe('getStatusColor', () => {
    it('should return orange for Pending', () => {
      expect(getStatusColor('Pending')).toBe('#f59e0b');
    });

    it('should return blue for InProgress', () => {
      expect(getStatusColor('InProgress')).toBe('#3b82f6');
    });

    it('should return green for Completed', () => {
      expect(getStatusColor('Completed')).toBe('#10b981');
    });

    it('should return gray for unknown status', () => {
      expect(getStatusColor('Unknown')).toBe('#d1d5db');
    });
  });

  describe('getProgressWidth', () => {
    it('should return 15 for Pending', () => {
      expect(getProgressWidth('Pending' as TaskStatus)).toBe(15);
    });

    it('should return 55 for InProgress', () => {
      expect(getProgressWidth('InProgress' as TaskStatus)).toBe(55);
    });

    it('should return 100 for Completed', () => {
      expect(getProgressWidth('Completed' as TaskStatus)).toBe(100);
    });

    it('should return 0 for unknown status', () => {
      expect(getProgressWidth('Unknown' as TaskStatus)).toBe(0);
    });
  });

  describe('getProgressColor', () => {
    it('should call getStatusColor', () => {
      expect(getProgressColor('Pending')).toBe(getStatusColor('Pending'));
      expect(getProgressColor('Completed')).toBe(getStatusColor('Completed'));
    });
  });
});