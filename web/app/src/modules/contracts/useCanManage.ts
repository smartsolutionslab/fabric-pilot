import { useGetContractsPermissionsManageQuery } from '@/api/generated';
import { httpStatus } from '@/api/httpStatus';

/** What the module's permission probe answered: 200 grants Manage, 403 refuses it, and anything else is a failure to show. */
export type ManagePermission = 'checking' | 'granted' | 'refused' | 'failed';

/** Whether the caller may manage contracts: the module's permission probe answers 200 only to a holder of contracts.manage. */
export function useCanManage(): ManagePermission {
  const { isSuccess, error } = useGetContractsPermissionsManageQuery();
  if (isSuccess) {
    return 'granted';
  }
  if (error === undefined) {
    return 'checking';
  }
  return httpStatus(error) === 403 ? 'refused' : 'failed';
}
